using System.Text.Json;
using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Thin client for the public MangaDex API (https://api.mangadex.org).
    /// No authentication is needed for the endpoints used here. Cover images are
    /// served from https://uploads.mangadex.org/covers/{mangaId}/{fileName}.256.jpg
    /// and cached on disk + memory so placeholders fill quickly on later runs.
    /// </summary>
    public static class MangaDexService
    {
        private const string ApiBase = "https://api.mangadex.org";
        private const string CoverBase = "https://uploads.mangadex.org/covers";

        private static readonly HttpClient Http = CreateClient();
        private static readonly Dictionary<string, byte[]> MemoryCache = new();
        private static readonly SemaphoreSlim DownloadGate = new(6);
        private static readonly string CoverDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hachimi", "covers");

        private static HttpClient CreateClient()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Hachimi/1.0 (Windows Forms manga library)");
            client.Timeout = TimeSpan.FromSeconds(20);
            return client;
        }

        // ---------- endpoints ----------

        public static async Task<List<BookInfo>> SearchAsync(string query, int limit = 24)
        {
            string url = $"{ApiBase}/manga?title={Uri.EscapeDataString(query)}"
                + "&order[relevance]=desc"
                + $"&limit={limit}"
                + "&includes[]=cover_art&includes[]=author"
                + "&contentRating[]=safe&contentRating[]=suggestive"
                + "&hasAvailableChapters=true";
            return await FetchListAsync(url);
        }

        public static async Task<List<BookInfo>> GetPopularAsync(int limit = 12, int offset = 0)
        {
            string url = $"{ApiBase}/manga?order[followedCount]=desc"
                + $"&limit={limit}&offset={offset}"
                + "&includes[]=cover_art&includes[]=author"
                + "&contentRating[]=safe&contentRating[]=suggestive"
                + "&hasAvailableChapters=true";
            return await FetchListAsync(url);
        }

        public static async Task<List<BookInfo>> GetLatestAsync(int limit = 12, int offset = 0)
        {
            string url = $"{ApiBase}/manga?order[createdAt]=desc"
                + $"&limit={limit}&offset={offset}"
                + "&includes[]=cover_art&includes[]=author"
                + "&contentRating[]=safe&contentRating[]=suggestive"
                + "&hasAvailableChapters=true";
            return await FetchListAsync(url);
        }

        public static async Task<BookInfo?> GetBookAsync(string mangaId)
        {
            string url = $"{ApiBase}/manga/{Uri.EscapeDataString(mangaId)}?includes[]=cover_art&includes[]=author";
            try
            {
                using var doc = await GetJsonAsync(url);
                var data = doc.RootElement.GetProperty("data");
                var book = ParseManga(data);
                return book;
            }
            catch
            {
                return null;
            }
        }

        // ---------- covers ----------

        public static async Task<Image?> GetCoverAsync(BookInfo book)
        {
            if (string.IsNullOrEmpty(book.CoverFileName) || string.IsNullOrEmpty(book.MangaId))
                return null;

            string key = book.MangaId;
            byte[]? bytes = null;

            if (MemoryCache.TryGetValue(key, out var cached))
                bytes = cached;

            string diskPath = Path.Combine(CoverDir, key + ".img");
            if (bytes == null && File.Exists(diskPath))
            {
                try { bytes = await File.ReadAllBytesAsync(diskPath); }
                catch { /* fall through to download */ }
            }

            if (bytes == null)
            {
                await DownloadGate.WaitAsync();
                try
                {
                    string url = $"{CoverBase}/{book.MangaId}/{book.CoverFileName}.256.jpg";
                    bytes = await Http.GetByteArrayAsync(url);
                    Directory.CreateDirectory(CoverDir);
                    try { await File.WriteAllBytesAsync(diskPath, bytes); } catch { /* cache write is optional */ }
                }
                finally
                {
                    DownloadGate.Release();
                }
            }

            if (bytes == null || bytes.Length == 0) return null;
            MemoryCache[key] = bytes;

            var ms = new MemoryStream(bytes);
            try
            {
                return new Bitmap(ms); // Bitmap decodes fully, keeping ownership of nothing
            }
            catch
            {
                ms.Dispose();
                return null;
            }
        }

        // ---------- genres ----------

        private static Dictionary<string, string>? _tagMap;

        /// <summary>Maps localized genre/tag names to their MangaDex tag UUIDs.</summary>
        public static async Task<Dictionary<string, string>> GetGenresAsync()
        {
            if (_tagMap != null) return _tagMap;

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using var doc = await GetJsonAsync($"{ApiBase}/manga/tag");
                foreach (var tag in doc.RootElement.EnumerateArray())
                {
                    string id = tag.TryGetProperty("id", out var idEl) ? (idEl.GetString() ?? "") : "";
                    if (string.IsNullOrEmpty(id)) continue;
                    if (tag.TryGetProperty("attributes", out var attrs) &&
                        attrs.TryGetProperty("name", out var names))
                    {
                        foreach (var prop in names.EnumerateObject())
                        {
                            var label = prop.Value.GetString();
                            if (!string.IsNullOrEmpty(label)) { map[label!] = id; break; }
                        }
                    }
                }
            }
            catch
            {
                // Offline: callers fall back to grouping the books they already have.
            }
            _tagMap = map;
            return map;
        }

        /// <summary>Most followed titles carrying a given genre tag.</summary>
        public static async Task<List<BookInfo>> GetByGenreAsync(string tagId, int limit = 10)
        {
            string url = $"{ApiBase}/manga?includedTags[]={Uri.EscapeDataString(tagId)}"
                + "&includedTagsMode=AND"
                + "&order[followedCount]=desc"
                + $"&limit={limit}"
                + "&includes[]=cover_art&includes[]=author"
                + "&contentRating[]=safe&contentRating[]=suggestive"
                + "&hasAvailableChapters=true";
            return await FetchListAsync(url);
        }

        // ---------- parsing ----------

        private static async Task<List<BookInfo>> FetchListAsync(string url)        {
            var result = new List<BookInfo>();
            try
            {
                using var doc = await GetJsonAsync(url);
                foreach (var node in doc.RootElement.GetProperty("data").EnumerateArray())
                {
                    var book = ParseManga(node);
                    if (!string.IsNullOrEmpty(book.Title))
                        result.Add(book);
                }
            }
            catch
            {
                // Network hiccup: caller shows whatever it managed to get.
            }
            return result;
        }

        private static async Task<JsonDocument> GetJsonAsync(string url)
        {
            using var stream = await Http.GetStreamAsync(url);
            return await JsonDocument.ParseAsync(stream);
        }

        private static BookInfo ParseManga(JsonElement node)
        {
            var book = new BookInfo { MangaId = node.GetProperty("id").GetString() ?? "" };

            if (node.TryGetProperty("attributes", out var attrs))
            {
                book.Title = PickLocalized(attrs, "title");
                book.Description = PickLocalized(attrs, "description");
                book.Status = attrs.TryGetProperty("status", out var st) ? (st.GetString() ?? "") : "";

                if (attrs.TryGetProperty("year", out var year) && year.ValueKind == JsonValueKind.Number)
                    book.Year = year.GetInt32().ToString();
                else if (attrs.TryGetProperty("year", out var y2) && y2.ValueKind == JsonValueKind.String)
                    book.Year = y2.GetString() ?? "";

                if (attrs.TryGetProperty("altTitles", out var alts) && string.IsNullOrEmpty(book.Title))
                {
                    foreach (var alt in alts.EnumerateArray())
                    {
                        foreach (var prop in alt.EnumerateObject())
                        {
                            var t = prop.Value.GetString();
                            if (!string.IsNullOrEmpty(t)) { book.Title = t; break; }
                        }
                        if (!string.IsNullOrEmpty(book.Title)) break;
                    }
                }

                if (attrs.TryGetProperty("tags", out var tags))
                {
                    foreach (var tag in tags.EnumerateArray())
                    {
                        if (tag.TryGetProperty("attributes", out var ta) &&
                            ta.TryGetProperty("name", out var name))
                        {
                            foreach (var prop in name.EnumerateObject())
                            {
                                var g = prop.Value.GetString();
                                if (!string.IsNullOrEmpty(g)) book.Genres.Add(g);
                                break;
                            }
                        }
                    }
                }
            }

            if (node.TryGetProperty("relationships", out var rels))
            {
                foreach (var rel in rels.EnumerateArray())
                {
                    string type = rel.TryGetProperty("type", out var t) ? (t.GetString() ?? "") : "";
                    if (type == "cover_art" && rel.TryGetProperty("attributes", out var ca))
                        book.CoverFileName = ca.TryGetProperty("fileName", out var f) ? (f.GetString() ?? "") : "";
                    else if (type == "author" && rel.TryGetProperty("attributes", out var aa))
                        book.Author = aa.TryGetProperty("name", out var n) ? (n.GetString() ?? "") : "";
                }
            }

            return book;
        }

        private static string PickLocalized(JsonElement attrs, string field)
        {
            if (!attrs.TryGetProperty(field, out var value) || value.ValueKind != JsonValueKind.Object)
                return "";
            if (value.TryGetProperty("en", out var en))
            {
                var s = en.GetString();
                if (!string.IsNullOrEmpty(s)) return s;
            }
            foreach (var prop in value.EnumerateObject())
            {
                var s = prop.Value.GetString();
                if (!string.IsNullOrEmpty(s)) return s;
            }
            return "";
        }
    }
}
