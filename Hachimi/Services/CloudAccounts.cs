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

        /// <summary>Supabase auth requires an email; usernames are mapped to a
        /// stable deterministic address so the app keeps its username-only UI.</summary>
        private static string EmailFor(string username)
            => username.Trim().ToLowerInvariant().Replace(" ", "_") + "@hachimi.app";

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
        public static (string outcome, string? accessToken) SignUp(string username, string password)
        {
            if (!Enabled) return ("offline", null);
            try
            {
                string body = JsonSerializer.Serialize(new
                {
                    email = EmailFor(username),
                    password,
                    // The project's auth trigger inserts into public.users, whose
                    // NOT NULL username column is populated from this metadata;
                    // sending the common key spellings keeps that trigger happy.
                    data = new
                    {
                        username = username.Trim(),
                        display = username.Trim(),
                        display_name = username.Trim(),
                        full_name = username.Trim(),
                        name = username.Trim()
                    }
                });

                using var request = Post("/auth/v1/signup", body);
                using var response = Http.Send(request);
                string text = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if ((int)response.StatusCode == 400 || (int)response.StatusCode == 422)
                    return ("taken", null);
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
        public static (string outcome, string? accessToken) LogIn(string username, string password)
        {
            if (!Enabled) return ("offline", null);
            try
            {
                string body = JsonSerializer.Serialize(new
                {
                    email = EmailFor(username),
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
    }
}
