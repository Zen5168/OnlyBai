using System.Text.Json;
using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Thin client for the public MangaDex API (https://api.mangadex.org).
    /// No authentication is needed for the endpoints used here. Cover images are
    /// served from uploads.mangadex.org and cached on disk + memory so placeholders
    /// fill quickly on later runs. Requests pass a small gate with one retry so the
    /// app stays polite to the API on flaky networks.
    /// </summary>
    public static class MangaDexService
    {
        private const string ApiBase = "https://api.mangadex.org";
        private const string CoverBase = "https://uploads.mangadex.org/covers";

        private static readonly HttpClient Http = CreateClient();
        private static readonly Dictionary<string, byte[]> MemoryCache = new();
        private static readonly SemaphoreSlim DownloadGate = new(6);
        private static readonly SemaphoreSlim ApiGate = new(2);
        private static string _clearanceCookies = "";
        private static string _solvedUserAgent = "";

        /// <summary>Called by CloudflareSolver once it has the cf_clearance cookie.</summary>
        public static void ApplyClearanceCookies(string cookieHeader, string userAgent)
        {
            _clearanceCookies = cookieHeader;
            _solvedUserAgent = userAgent;
        }
        private static readonly string CoverDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hachimi", "covers");

        /// <summary>Updated as requests succeed or fail; drives the offline banner.</summary>
        public static bool Online { get; private set; } = true;

        /// <summary>Human-readable reason for the last transport failure.</summary>
        public static string LastBlockReason { get; private set; } = "";

        private static readonly Dictionary<string, (string BaseUrl, string Hash, List<string> Files)> PageCache = new();

        private static HttpClient CreateClient()
        {
            var client = new HttpClient();
            // MangaDex fronts its API with bot checks that are friendlier to
            // browser-like agents than bare SDK identifiers.
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Hachimi/1.0 (manga library)");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            client.Timeout = TimeSpan.FromSeconds(20);
            return client;
        }

        // ---------- endpoints ----------

        public static async Task<List<BookInfo>> SearchAsync(
            string query, int limit = 24, string? status = null, string? tagId = null)
        {
            string url = $"{ApiBase}/manga?title={Uri.EscapeDataString(query)}"
                + "&order[relevance]=desc"
                + $"&limit={limit}"
                + "&includes[]=cover_art&includes[]=author"
                + "&contentRating[]=safe&contentRating[]=suggestive"
                + "&hasAvailableChapters=true";

            if (!string.IsNullOrEmpty(status) && status != "Any")
                url += $"&status[]={Uri.EscapeDataString(status.ToLowerInvariant())}";
            if (!string.IsNullOrEmpty(tagId))
                url += $"&includedTags[]={Uri.EscapeDataString(tagId)}&includedTagsMode=AND";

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
                using var doc = await GetJsonAsync(url, core: false);
                return ParseManga(doc.RootElement.GetProperty("data"));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Ratings/follow counts for a batch of manga, from /statistics/manga.</summary>
        public static async Task<Dictionary<string, double>> GetRatingsAsync(IEnumerable<string> mangaIds)
        {
            var ratings = new Dictionary<string, double>();
            string ids = string.Join("", mangaIds.Select(id => $"&manga[]={Uri.EscapeDataString(id)}"));
            if (ids.Length == 0) return ratings;

            try
            {
                using var doc = await GetJsonAsync($"{ApiBase}/statistics/manga?limit=100{ids}", core: false);
                if (!doc.RootElement.TryGetProperty("statistics", out var stats)) return ratings;

                foreach (var entry in stats.EnumerateObject())
                {
                    double score = 0;
                    if (entry.Value.TryGetProperty("rating", out var rating) &&
                        rating.TryGetProperty("average", out var avg) &&
                        avg.ValueKind == JsonValueKind.Number)
                    {
                        score = avg.GetDouble();
                    }
                    ratings[entry.Name] = score;
                }
            }
            catch
            {
                // Statistics are a nice-to-have ordering; ignore failures.
            }
            return ratings;
        }

        // ---------- chapters / reading ----------

        /// <summary>Readable chapters (English, sorted ascending by chapter number).</summary>
        public static async Task<List<ChapterInfo>> GetChaptersAsync(string mangaId)
        {
            var chapters = new List<ChapterInfo>();
            string url = $"{ApiBase}/manga/{Uri.EscapeDataString(mangaId)}/feed"
                + "?translatedLanguage[]=en"
                + "&order[chapter]=asc&limit=500"
                + "&contentRating[]=safe&contentRating[]=suggestive";

            try
            {
                using var doc = await GetJsonAsync(url, core: true);
                foreach (var node in doc.RootElement.GetProperty("data").EnumerateArray())
                {
                    string id = node.GetProperty("id").GetString() ?? "";
                    if (!node.TryGetProperty("attributes", out var attrs)) continue;

                    string number = attrs.TryGetProperty("chapter", out var ch) ? (ch.GetString() ?? "") : "";
                    string title = attrs.TryGetProperty("title", out var t) ? (t.GetString() ?? "") : "";
                    int pages = attrs.TryGetProperty("pages", out var p) && p.ValueKind == JsonValueKind.Number
                        ? p.GetInt32()
                        : 0;
                    string external = attrs.TryGetProperty("externalUrl", out var ex) && ex.ValueKind == JsonValueKind.String
                        ? (ex.GetString() ?? "")
                        : "";

                    // Skip placeholder chapters hosted outside MangaDex's reader.
                    if (pages <= 0 || !string.IsNullOrEmpty(external)) continue;
                    if (!double.TryParse(number, out double parsed)) parsed = double.MaxValue;

                    string label = $"Ch. {number}";
                    if (!string.IsNullOrEmpty(title)) label += " - " + title;

                    chapters.Add(new ChapterInfo
                    {
                        ChapterId = id,
                        Label = label,
                        Number = parsed,
                        Pages = pages
                    });
                }
            }
            catch
            {
                // Offline or removed feed: the reader shows whatever it managed to load.
            }

            return chapters.OrderBy(c => c.Number).ToList();
        }

        /// <summary>Page image URLs for one chapter, cached per session.</summary>
        public static async Task<(string BaseUrl, string Hash, List<string> Files)> GetChapterPagesAsync(string chapterId)
        {
            if (PageCache.TryGetValue(chapterId, out var cached)) return cached;

            var empty = ("", "", new List<string>());
            try
            {
                using var doc = await GetJsonAsync($"{ApiBase}/at-home/server/{Uri.EscapeDataString(chapterId)}", core: false);
                string baseUrl = doc.RootElement.TryGetProperty("baseUrl", out var b) ? (b.GetString() ?? "") : "";
                if (!doc.RootElement.TryGetProperty("chapter", out var chapter)) return empty;

                string hash = chapter.TryGetProperty("hash", out var h) ? (h.GetString() ?? "") : "";
                var files = new List<string>();
                if (chapter.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
                {
                    foreach (var file in data.EnumerateArray())
                    {
                        var name = file.GetString();
                        if (!string.IsNullOrEmpty(name)) files.Add(name!);
                    }
                }

                var result = (baseUrl, hash, files);
                PageCache[chapterId] = result;
                return result;
            }
            catch
            {
                return empty;
            }
        }

        public static async Task<Image?> GetPageImageAsync(string baseUrl, string hash, string file)
        {
            string key = hash + "/" + file;
            if (PageImageCache.TryGetValue(key, out var cached)) return cached;

            try
            {
                string url = $"{baseUrl}/data/{Uri.EscapeDataString(hash)}/{Uri.EscapeDataString(file)}";
                byte[] bytes = await Http.GetByteArrayAsync(url);
                var ms = new MemoryStream(bytes);
                Image? image = null;
                try { image = new Bitmap(ms); }
                catch { ms.Dispose(); }

                if (image != null) PageImageCache[key] = image;
                return image;
            }
            catch
            {
                return null;
            }
        }

        // Page images are owned by this cache: viewers must never dispose them.
        private static readonly Dictionary<string, Image> PageImageCache = new();

        // ---------- genres ----------

        private static Dictionary<string, string>? _tagMap;

        /// <summary>Maps localized genre/tag names to their MangaDex tag UUIDs.</summary>
        public static async Task<Dictionary<string, string>> GetGenresAsync()
        {
            if (_tagMap != null) return _tagMap;

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using var doc = await GetJsonAsync($"{ApiBase}/manga/tag", core: false);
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
            if (string.IsNullOrEmpty(tagId))
                return await GetPopularAsync(limit);

            string url = $"{ApiBase}/manga?includedTags[]={Uri.EscapeDataString(tagId)}"
                + "&includedTagsMode=AND"
                + "&order[followedCount]=desc"
                + $"&limit={limit}"
                + "&includes[]=cover_art&includes[]=author"
                + "&contentRating[]=safe&contentRating[]=suggestive"
                + "&hasAvailableChapters=true";
            return await FetchListAsync(url, core: false);
        }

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

            // Detect a challenge page delivered as a "cover image".
            if (bytes.Length < 4096 && bytes.Length > 0 && bytes[0] == (byte)'<')
                return null; // not an image

            var ms = new MemoryStream(bytes);
            try
            {
                return new Bitmap(ms);
            }
            catch
            {
                ms.Dispose();
                return null;
            }
        }

        /// <summary>Warms the cover cache for stored snapshots; called once the UI is idle.</summary>
        public static async Task PrefetchCoversAsync()
        {
            foreach (var book in AppStore.Data.BookCache.Values)
            {
                try { await GetCoverAsync(book); }
                catch { /* prefetch is opportunistic */ }
            }
        }

        /// <summary>Cheap core request used to refresh the online state on demand.</summary>
        public static async Task<bool> ProbeAsync()
        {
            try
            {
                using var doc = await GetJsonAsync($"{ApiBase}/manga?limit=1", core: true);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ---------- transport ----------

        private static async Task<List<BookInfo>> FetchListAsync(string url, bool core = true)
        {
            var result = new List<BookInfo>();
            try
            {
                using var doc = await GetJsonAsync(url, core);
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

        private static async Task<JsonDocument> GetJsonAsync(string url, bool core)
        {
            await ApiGate.WaitAsync();
            try
            {
                Exception lastFailure;
                try
                {
                    var doc = await FetchDocumentAsync(url);
                    if (core) { Online = true; LastBlockReason = ""; }
                    await Task.Delay(150);
                    return doc;
                }
                catch (Exception first)
                {
                    lastFailure = first;
                }

                try
                {
                    var doc = await FetchDocumentAsync(url);
                    if (core) { Online = true; LastBlockReason = ""; }
                    await Task.Delay(150);
                    return doc;
                }
                catch (Exception second)
                {
                    lastFailure = second;
                }

                // Optional endpoints never drag the shared online state down;
                // they only record why they failed.
                if (core) Online = false;
                LastBlockReason = lastFailure.Message;
                throw lastFailure;
            }
            finally
            {
                ApiGate.Release();
            }
        }

        private static async Task<JsonDocument> FetchDocumentAsync(string url)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);

            // Inject Cloudflare clearance cookies when available.
            if (!string.IsNullOrEmpty(_clearanceCookies))
                req.Headers.TryAddWithoutValidation("Cookie", _clearanceCookies);
            if (!string.IsNullOrEmpty(_solvedUserAgent))
                req.Headers.TryAddWithoutValidation("User-Agent", _solvedUserAgent);
            req.Headers.TryAddWithoutValidation("Referer", "https://mangadex.org/");

            using var response = await Http.SendAsync(req);
            var bytes = await response.Content.ReadAsByteArrayAsync();

            // MangaDex answers bot challenges with HTTP 200 + HTML. Detect that
            // before JSON parsing so callers see an API-block, not empty data.
            foreach (byte b in bytes)
            {
                if (b == (byte)' ' || b == (byte)'\t' || b == (byte)'\r' || b == (byte)'\n') continue;
                if (b == (byte)'<')
                    throw new InvalidOperationException("MangaDex returned a bot-verification page instead of API data");
                break;
            }

            return JsonDocument.Parse(bytes);
        }

        // ---------- parsing ----------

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
