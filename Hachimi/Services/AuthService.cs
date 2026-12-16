using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Hachimi.Services
{
    /// Talks to Supabase Auth (GoTrue) over its REST API. Usernames are mapped to a hidden email.
    internal sealed class AuthService
    {
        public static AuthService Instance { get; } = new();

        public const int MinPasswordLength = 6;

        private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
        private static readonly Regex UsernameRegex = new("^[A-Za-z0-9_]{3,20}$", RegexOptions.Compiled);

        private AuthSession? _session;

        private AuthService() { }

        public bool IsSignedIn => _session != null;
        public string? Username => _session?.Username;
        public string? UserId => _session?.UserId;

        /// Returns an error message, or null if the username is valid.
        public static string? ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return "Enter a username.";
            if (!UsernameRegex.IsMatch(username.Trim()))
                return "Username must be 3-20 characters: letters, numbers or underscore only.";
            return null;
        }

        private static string ToEmail(string username) =>
            $"{username.Trim().ToLowerInvariant()}@{SupabaseConfig.EmailDomain}";

        // ---------- Public API ----------

        public async Task<AuthResult> SignUpAsync(string username, string password)
        {
            string? usernameError = ValidateUsername(username);
            if (usernameError != null) return AuthResult.Fail(usernameError);
            if (password.Length < MinPasswordLength)
                return AuthResult.Fail($"Password must be at least {MinPasswordLength} characters.");

            username = username.Trim();
            var body = new
            {
                email = ToEmail(username),
                password,
                data = new { username }
            };

            try
            {
                var (ok, text) = await PostAsync("auth/v1/signup", body).ConfigureAwait(false);
                if (!ok) return AuthResult.Fail(ParseError(text));

                AuthSession? session = ParseSession(text, username);
                if (session == null)
                    return AuthResult.Fail("Your account was created, but Supabase still requires email confirmation. " +
                                           "Turn off \"Confirm email\" in Authentication > Sign In / Providers > Email.");

                SetSession(session);
                return AuthResult.Ok();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return AuthResult.Fail("Can't reach the server. Check your internet connection and try again.");
            }
        }

        public async Task<AuthResult> SignInAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return AuthResult.Fail("Enter your username and password.");

            username = username.Trim();
            var body = new { email = ToEmail(username), password };

            try
            {
                var (ok, text) = await PostAsync("auth/v1/token?grant_type=password", body).ConfigureAwait(false);
                if (!ok) return AuthResult.Fail(ParseError(text));

                AuthSession? session = ParseSession(text, username);
                if (session == null) return AuthResult.Fail("Unexpected response from the server.");

                SetSession(session);
                return AuthResult.Ok();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return AuthResult.Fail("Can't reach the server. Check your internet connection and try again.");
            }
        }

        /// Restores the saved session on app start (refreshing it if needed).
        public async Task<bool> TryRestoreSessionAsync()
        {
            AuthSession? saved = SessionStore.Load();
            if (saved == null) return false;

            if (!saved.IsExpiredOrNearExpiry)
            {
                _session = saved;
                return true;
            }

            _session = saved;
            if (await RefreshAsync().ConfigureAwait(false)) return true;

            // Refresh failed. If we are just offline, keep the saved login instead of logging out.
            return _session != null;
        }

        /// Returns a valid access token for calling Supabase APIs (refreshing it if it is about to expire),
        /// or null if the user is not signed in.
        public async Task<string?> GetAccessTokenAsync()
        {
            if (_session == null) return null;
            if (_session.IsExpiredOrNearExpiry) await RefreshAsync().ConfigureAwait(false);
            return _session?.AccessToken;
        }

        public async Task SignOutAsync()
        {
            AuthSession? session = _session;
            _session = null;
            SessionStore.Clear();

            if (session == null) return;
            try
            {
                await PostAsync("auth/v1/logout", new { }, session.AccessToken).ConfigureAwait(false);
            }
            catch
            {
                // Local sign-out already happened; the server call is best-effort.
            }
        }

        // ---------- Internals ----------

        private void SetSession(AuthSession session)
        {
            _session = session;
            SessionStore.Save(session);
        }

        /// Exchanges the refresh token for a new session. Returns false on failure; the session is cleared
        /// only when the server explicitly rejects the refresh token (not on network errors).
        private async Task<bool> RefreshAsync()
        {
            AuthSession? current = _session;
            if (current == null || string.IsNullOrEmpty(current.RefreshToken)) return false;

            try
            {
                var (ok, text) = await PostAsync("auth/v1/token?grant_type=refresh_token",
                    new { refresh_token = current.RefreshToken }).ConfigureAwait(false);

                if (!ok)
                {
                    _session = null;
                    SessionStore.Clear();
                    return false;
                }

                AuthSession? refreshed = ParseSession(text, current.Username);
                if (refreshed == null) return false;

                SetSession(refreshed);
                return true;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return false;
            }
        }

        private static async Task<(bool Ok, string Text)> PostAsync(string path, object body, string? bearerToken = null)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{SupabaseConfig.Url}/{path}");
            request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
            if (bearerToken != null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await Http.SendAsync(request).ConfigureAwait(false);
            string text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return (response.IsSuccessStatusCode, text);
        }

        private static AuthSession? ParseSession(string json, string fallbackUsername)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement root = doc.RootElement;

                if (root.ValueKind != JsonValueKind.Object ||
                    !root.TryGetProperty("access_token", out JsonElement accessToken) ||
                    accessToken.ValueKind != JsonValueKind.String)
                    return null;

                string refreshToken = root.TryGetProperty("refresh_token", out JsonElement rt) &&
                                      rt.ValueKind == JsonValueKind.String ? rt.GetString() ?? "" : "";

                long expiresIn = 3600;
                if (root.TryGetProperty("expires_in", out JsonElement ei) && ei.TryGetInt64(out long seconds))
                    expiresIn = seconds;

                string userId = "";
                string username = fallbackUsername;
                if (root.TryGetProperty("user", out JsonElement user) && user.ValueKind == JsonValueKind.Object)
                {
                    if (user.TryGetProperty("id", out JsonElement id) && id.ValueKind == JsonValueKind.String)
                        userId = id.GetString() ?? "";

                    if (user.TryGetProperty("user_metadata", out JsonElement meta) &&
                        meta.ValueKind == JsonValueKind.Object &&
                        meta.TryGetProperty("username", out JsonElement name) &&
                        name.ValueKind == JsonValueKind.String)
                        username = name.GetString() ?? fallbackUsername;
                }

                return new AuthSession
                {
                    AccessToken = accessToken.GetString() ?? "",
                    RefreshToken = refreshToken,
                    ExpiresAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expiresIn,
                    UserId = userId,
                    Username = username
                };
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static string ParseError(string text)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(text);
                JsonElement root = doc.RootElement;

                string code = GetString(root, "error_code") ?? GetString(root, "error") ?? "";
                string message = GetString(root, "msg") ?? GetString(root, "message") ??
                                 GetString(root, "error_description") ?? "";

                return code switch
                {
                    "invalid_credentials" => "Incorrect username or password.",
                    "user_already_exists" or "email_exists" => "That username is already taken.",
                    "weak_password" => message.Length > 0 ? message : "That password is too weak.",
                    "email_address_invalid" =>
                        "Supabase rejected the generated email domain. Change SupabaseConfig.EmailDomain to a real domain.",
                    "over_request_rate_limit" or "over_email_send_rate_limit" =>
                        "Too many attempts. Please wait a bit and try again.",
                    "signup_disabled" => "Sign-ups are disabled for this project.",
                    _ => message.Length > 0 ? message : "Something went wrong. Please try again."
                };
            }
            catch (JsonException)
            {
                return "Unexpected response from the server.";
            }
        }

        private static string? GetString(JsonElement element, string name) =>
            element.ValueKind == JsonValueKind.Object &&
            element.TryGetProperty(name, out JsonElement value) &&
            value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
    }
}
