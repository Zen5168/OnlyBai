using System.Text;
using System.Text.Json;

namespace Hachimi.Services
{
    /// <summary>
    /// Cloud credential storage backed by a Supabase project's auth API.
    /// Scope: accounts ONLY. Collections, favorites, bookmarks, snapshots and
    /// reading progress stay in the local JSON store.
    ///
    /// Configuration comes from environment variables so nothing secret is
    /// compiled into the exe:
    ///   HACHIMI_SUPABASE_URL      project URL (falls back to the known default)
    ///   HACHIMI_SUPABASE_ANON_KEY publishable anon key; without it this layer
    ///                             disables itself and local auth is used.
    /// </summary>
    public static class CloudAccounts
    {
        private const string DefaultUrlRaw = "https://wlugsbfjxxahvrqxtmsr.supabase.cohere";

        // Publishable (anon) key: safe to embed in the client by design; the
        // service-role key must never appear here.
        private const string DefaultPublishableKey = "sb_publishable_41XULOcUTlbhQ5sfWYPQpw_R_1Y-pGL";

        private static readonly HttpClient Http = MakeClient();
        private static readonly string Url = ResolveUrl();

        public static bool Enabled { get; private set; } = ResolveEnabled();

        private static HttpClient MakeClient()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            return client;
        }

        private static string AnonKey()
        {
            string? key = Environment.GetEnvironmentVariable("HACHIMI_SUPABASE_ANON_KEY");
            if (string.IsNullOrWhiteSpace(key))
                key = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY");
            if (string.IsNullOrWhiteSpace(key))
                key = Environment.GetEnvironmentVariable("HACHIMI_SUPABASE_PUBLISHABLE_KEY");
            if (string.IsNullOrWhiteSpace(key))
                key = DefaultPublishableKey;
            return (key ?? "").Trim();
        }

        private static bool ResolveEnabled()
        {
            // Without an anon key every auth call would 401; run local-only instead.
            return !string.IsNullOrEmpty(AnonKey()) && !string.IsNullOrEmpty(Url);
        }

        private static string ResolveUrl()
        {
            string raw = (Environment.GetEnvironmentVariable("HACHIMI_SUPABASE_URL") ?? DefaultUrlRaw)
                .Trim()
                .TrimEnd('/');

            // The pasted project reference carried a mistyped domain
            // ("supabase.cohere"); Supabase projects always live on supabase.co.
            if (raw.EndsWith(".supabase.cohere", StringComparison.OrdinalIgnoreCase))
                raw = raw[..^"here".Length]; // ".cohere" -> ".co"

            if (!raw.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                raw = "https://" + raw;

            return raw;
        }

        /// <summary>
        /// Email/Gmail identity: the address itself is the account id. Legacy
        /// usernames still validate against the local mirror fallback.
        /// </summary>
        private static string Identity(string identifier)
            => identifier.Trim().ToLowerInvariant();

        /// <summary>Friendly display name derived from an email address.</summary>
        private static string LocalPart(string identifier)
        {
            string id = identifier.Trim();
            int at = id.IndexOf('@');
            return at > 0 ? id[..at] : id;
        }

        public static bool LooksLikeEmail(string identifier)
        {
            string id = identifier.Trim();
            int at = id.IndexOf('@');
            return at > 0 && id.LastIndexOf('.') > at + 1 && id.Length - id.LastIndexOf('.') >= 3;
        }

        private static HttpRequestMessage Post(string path, string json)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, Url + path)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            string key = AnonKey();
            if (!string.IsNullOrEmpty(key))
            {
                request.Headers.Add("apikey", key);
                request.Headers.Add("Authorization", "Bearer " + key);
            }
            return request;
        }

        /// <summary>
        /// Creates the account in Supabase. Returns ("", token) on success;
        /// ("taken", null) when the account already exists; ("offline", null)
        /// when the project cannot be reached.
        /// </summary>
        public static (string outcome, string? accessToken) SignUp(string identifier, string password)
        {
            if (!Enabled) return ("offline", null);
            try
            {
                string body = JsonSerializer.Serialize(new
                {
                    email = Identity(identifier),
                    password,
                    // The project's auth trigger inserts into public.users, whose
                    // NOT NULL username column is populated from this metadata;
                    // sending the common key spellings keeps that trigger happy.
                    data = new
                    {
                        username = LocalPart(identifier),
                        display = LocalPart(identifier),
                        display_name = LocalPart(identifier),
                        full_name = LocalPart(identifier),
                        name = LocalPart(identifier)
                    }
                });

                using var request = Post("/auth/v1/signup", body);
                using var response = Http.Send(request);
                string text = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if ((int)response.StatusCode == 422 || (int)response.StatusCode == 400)
                {
                    // Already registered? Prove ownership with the typed password:
                    // a successful grant both confirms existence and logs the user in.
                    var existing = LogIn(identifier, password);
                    if (existing.outcome == "")
                        return ("exists", existing.accessToken);

                    return ("taken", null);
                }
                if (!response.IsSuccessStatusCode)
                    return ("offline", null);

                using var doc = JsonDocument.Parse(text);
                if (doc.RootElement.TryGetProperty("access_token", out var token))
                    return ("", token.GetString());
                // Email-confirmation projects return no token; credentials exist,
                // so treat signup as done and let login fetch a session.
                return ("", null);
            }
            catch
            {
                return ("offline", null);
            }
        }

        /// <summary>
        /// Validates credentials against Supabase. Returns ("", token) on success,
        /// ("bad", null) on wrong credentials/unknown account, ("offline", null)
        /// when the project cannot be reached.
        /// </summary>
        public static (string outcome, string? accessToken) LogIn(string identifier, string password)
        {
            if (!Enabled) return ("offline", null);
            try
            {
                string body = JsonSerializer.Serialize(new
                {
                    email = Identity(identifier),
                    password
                });

                using var request = Post("/auth/v1/token?grant_type=password", body);
                using var response = Http.Send(request);
                string text = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if ((int)response.StatusCode == 400)
                    return ("bad", null);
                if (!response.IsSuccessStatusCode)
                    return ("offline", null);

                using var doc = JsonDocument.Parse(text);
                if (doc.RootElement.TryGetProperty("access_token", out var token))
                    return ("", token.GetString());
                return ("bad", null);
            }
            catch
            {
                return ("offline", null);
            }
        }

        /// <summary>Quick reachability probe used by the offline banner logic.</summary>
        public static bool Probe()
        {
            if (!Enabled) return false;
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, Url + "/auth/v1/health");
                request.Headers.Add("apikey", AnonKey());
                using var response = Http.Send(request);
                return (int)response.StatusCode is 200 or 401 or 403;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sends the password-reset email for an account. Supabase answers
        /// identically whether or not the address is registered (enumeration
        /// protection), so the UI must report the same neutral outcome.
        /// </summary>
        public static (string outcome, string? accessToken) RecoverPassword(string identifier)
        {
            if (!Enabled) return ("offline", null);
            try
            {
                string body = JsonSerializer.Serialize(new { email = Identity(identifier) });
                using var request = Post("/auth/v1/recover", body);
                using var response = Http.Send(request);

                if (response.IsSuccessStatusCode || (int)response.StatusCode == 400)
                    return ("", null);

                return ("offline", null);
            }
            catch
            {
                return ("offline", null);
            }
        }
    }
}
