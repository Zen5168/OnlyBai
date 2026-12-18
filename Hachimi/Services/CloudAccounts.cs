using System.Text;
using System.Text.Json;

namespace Hachimi.Services
{
    public static class CloudAccounts
    {
        private const string DefaultUrlRaw = "https://wlugsbfjxxahvrqxtmsr.supabase.cohere";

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
            return !string.IsNullOrEmpty(AnonKey()) && !string.IsNullOrEmpty(Url);
        }

        private static string ResolveUrl()
        {
            string raw = (Environment.GetEnvironmentVariable("HACHIMI_SUPABASE_URL") ?? DefaultUrlRaw)
                .Trim()
                .TrimEnd('/');

            if (raw.EndsWith(".supabase.cohere", StringComparison.OrdinalIgnoreCase))
                raw = raw[..^"here".Length];

            if (!raw.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                raw = "https://" + raw;

            return raw;
        }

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

        public static (string outcome, string? accessToken) SignUp(string username, string password)
        {
            if (!Enabled) return ("offline", null);
            try
            {
                string body = JsonSerializer.Serialize(new
                {
                    email = EmailFor(username),
                    password,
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
                return ("", null);
            }
            catch
            {
                return ("offline", null);
            }
        }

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
