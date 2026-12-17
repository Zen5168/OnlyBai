using System.Text.Json;
using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Data layer backed by the Kitsu.io public API (https://kitsu.io/api/edge).
    /// No bot protection, no authentication required. Returns the same BookInfo /
    /// ChapterInfo model the rest of the app already uses.
    /// Covers are served from media.kitsu.app and cached identically to before.
    /// </summary>
    public static class KitsuService
    {
        private const string Base = "https://kitsu.io/api/edge";

        private static readonly HttpClient Http = MakeClient();
        private static readonly Dictionary<string, byte[]> _coverCache = new();
        private static readonly SemaphoreSlim _dl = new(6);
        private static readonly string _coverDir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Hachimi", "covers");
        private static readonly Dictionary<string, List<string>> _genreCache = new();

        public static bool Online { get; private set; } = true;
        public static string LastBlockReason { get; private set; } = "";

        private static HttpClient MakeClient()
        {
            var c = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
            c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.api+json");
            c.DefaultRequestHeaders.UserAgent.ParseAdd("Hachimi/1.0 (manga library)");
            return c;
        }

        // ── search ────────────────────────────────────────────────────────────

        public static Task<List<BookInfo>> SearchAsync(string query, int limit = 24,
            string? status = null, string? categorySlug = null)
        {
            var url = $"{Base}/manga?filter[text]={Uri.EscapeDataString(query)}" +
                      $"&page[limit]={Math.Min(limit, 20)}";
            if (!string.IsNullOrEmpty(status) && status != "Any")
                url += $"&filter[status]={Uri.EscapeDataString(status.ToLowerInvariant())}";
            if (!string.IsNullOrEmpty(categorySlug))
                url += $"&filter[categories]={Uri.EscapeDataString(categorySlug)}";
            return FetchListAsync(url, core: true);
        }

        public static Task<List<BookInfo>> GetPopularAsync(int limit = 12, int offset = 0)
        {
            var url = $"{Base}/manga?sort=-averageRating&page[limit]={Math.Min(limit, 20)}&page[offset]={offset}";
            return FetchListAsync(url, core: true);
        }

        public static Task<List<BookInfo>> GetLatestAsync(int limit = 12, int offset = 0)
        {
            var url = $"{Base}/manga?sort=-createdAt&page[limit]={Math.Min(limit, 20)}&page[offset]={offset}";
            return FetchListAsync(url, core: true);
        }

        public static async Task<BookInfo?> GetBookAsync(string kitsuId)
        {
            try
            {
                using var doc = await GetAsync($"{Base}/manga/{kitsuId}");
                var data = doc.RootElement.GetProperty("data");
                var book = ParseEntry(data);
                await HydrateGenresAsync(book, kitsuId);
                return book;
            }
            catch { return null; }
        }

        public static Task<List<BookInfo>> GetByGenreAsync(string categorySlug, int limit = 10)
        {
            var url = $"{Base}/manga?filter[categories]={Uri.EscapeDataString(categorySlug)}" +
                      $"&sort=-averageRating&page[limit]={Math.Min(limit, 20)}";
            return FetchListAsync(url, core: false);
        }

        // ── genres / tags ─────────────────────────────────────────────────────

        /// <summary>Returns slug→title map of all Kitsu categories, cached after first call.</summary>
        private static Dictionary<string, string>? _allCategories;
        public static async Task<Dictionary<string, string>> GetGenresAsync()
        {
            if (_allCategories != null) return _allCategories;
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                // Kitsu paginates categories; fetch a generous first page.
                using var doc = await GetAsync($"{Base}/categories?page[limit]=100&sort=title");
                foreach (var item in doc.RootElement.GetProperty("data").EnumerateArray())
                {
                    string id = item.GetProperty("id").GetString() ?? "";
                    string slug = item.TryGetProperty("attributes", out var a) &&
                                  a.TryGetProperty("slug", out var s) ? (s.GetString() ?? id) : id;
                    string title = a.TryGetProperty("title", out var t) ? (t.GetString() ?? slug) : slug;
                    if (!string.IsNullOrEmpty(title)) map[title] = slug;
                }
            }
            catch { /* return empty on failure */ }
            _allCategories = map;
            return map;
        }

        // ── covers ────────────────────────────────────────────────────────────

        public static async Task<Image?> GetCoverAsync(BookInfo book)
        {
            // Legacy snapshots (saved during the MangaDex era) carry a relative
            // cover filename instead of a full URL. Repair them against Kitsu so
            // stored entries keep rendering; ids stay untouched so references
            // held by favorites/bookmarks/collections/progress remain valid.
            if (!IsHttpUrl(book.CoverFileName))
            {
                await RepairSnapshotAsync(book);
                if (!IsHttpUrl(book.CoverFileName)) return null;
            }

            if (string.IsNullOrEmpty(book.CoverFileName)) return null;

            string key = book.MangaId;
            if (_coverCache.TryGetValue(key, out var cached))
                return DecodeImage(cached);

            string diskPath = Path.Combine(_coverDir, key + ".img");
            if (File.Exists(diskPath))
            {
                try
                {
                    var b = await File.ReadAllBytesAsync(diskPath);
                    if (LooksLikeImage(b))
                    {
                        _coverCache[key] = b;
                        return DecodeImage(b);
                    }
                    // Poisoned cache entry (e.g. a bot-wall HTML page saved as
                    // bytes during the blocked era): discard and re-download.
                    try { File.Delete(diskPath); } catch { }
                }
                catch { }
            }

            await _dl.WaitAsync();
            try
            {
                var bytes = await Http.GetByteArrayAsync(book.CoverFileName);
                if (!LooksLikeImage(bytes)) return null;
                Directory.CreateDirectory(_coverDir);
                try { await File.WriteAllBytesAsync(diskPath, bytes); } catch { }
                _coverCache[key] = bytes;
                return DecodeImage(bytes);
            }
            catch { return null; }
            finally { _dl.Release(); }
        }

        /// <summary>
        /// Real image bytes only: sane minimum length plus a known image-format
        /// magic prefix (JPEG/PNG/GIF/BMP/WebP). HTML challenge bodies fail here.
        /// </summary>
        private static bool LooksLikeImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 512) return false;

            if (bytes[0] == 0xFF && bytes[1] == 0xD8) return true; // JPEG
            if (bytes[0] == 0x89 && bytes[1] == 0x50) return true; // PNG
            if (bytes[0] == (byte)'G' && bytes[1] == (byte)'I') return true; // GIF
            if (bytes[0] == (byte)'B' && bytes[1] == (byte)'M') return true; // BMP
            if (bytes.Length > 12 && bytes[0] == (byte)'R' && bytes[1] == (byte)'I' && bytes[2] == (byte)'F' && bytes[8] == (byte)'W') return true; // WebP
            return false;
        }

        private static Image? DecodeImage(byte[] bytes)
        {
            try { return new Bitmap(new MemoryStream(bytes)); }
            catch { return null; }
        }

        private static bool IsHttpUrl(string? value)
            => !string.IsNullOrEmpty(value) &&
               value.StartsWith("http", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Re-matches a stored snapshot against the Kitsu catalog by title and copies
        /// the fresh fields (cover URL, slug, genres, status, ...) back onto the
        /// snapshot, which is then re-persisted. MangaId is deliberately preserved.
        /// </summary>
        public static async Task RepairSnapshotAsync(BookInfo book)
        {
            try
            {
                if (string.IsNullOrEmpty(book.Title)) return;

                var matches = await SearchAsync(book.Title, 5);
                var exact = matches.FirstOrDefault(m =>
                        string.Equals(m.Title?.Trim(), book.Title.Trim(), StringComparison.OrdinalIgnoreCase));
                var match = exact ?? matches.FirstOrDefault();

                if (match == null || string.IsNullOrEmpty(match.MangaId)) return;

                // Only an exact-title hit may replace the stored title; the fuzzy
                // fallback refreshes catalog fields but never renames the entry,
                // so a near-miss search cannot attach a different manga's cover
                // and title pair to the saved snapshot.
                if (exact != null)
                    book.Title = match.Title;

                book.Description = match.Description;
                book.CoverFileName = match.CoverFileName;
                book.Author = match.Author;
                book.Year = match.Year;
                book.Status = match.Status;
                book.UrlSlug = match.UrlSlug;
                book.Genres = match.Genres;

                AppStore.SaveBook(book);
            }
            catch
            {
                // Repair is best-effort; the card simply stays without a cover.
            }
        }

        public static async Task PrefetchCoversAsync()
        {
            foreach (var book in AppStore.Data.BookCache.Values)
            {
                try { await GetCoverAsync(book); } catch { }
            }
        }

        // ── chapters ──────────────────────────────────────────────────────────

        public static async Task<List<ChapterInfo>> GetChaptersAsync(string kitsuId)
        {
            var chapters = new List<ChapterInfo>();
            try
            {
                // Kitsu provides chapter metadata but not page images.
                // We'll return the chapter list from Kitsu for display, and attempt
                // MangaDex chapter pages via the at-home CDN as a secondary source
                // since CDN endpoints are not Cloudflare-protected.
                var url = $"{Base}/manga/{kitsuId}/chapters?page[limit]=20&sort=number";
                using var doc = await GetAsync(url);
                foreach (var node in doc.RootElement.GetProperty("data").EnumerateArray())
                {
                    string id = node.GetProperty("id").GetString() ?? "";
                    if (!node.TryGetProperty("attributes", out var attrs)) continue;

                    double num = attrs.TryGetProperty("number", out var n) && n.ValueKind == JsonValueKind.Number
                        ? n.GetDouble() : double.MaxValue;
                    string vol = attrs.TryGetProperty("volumeNumber", out var v) ? (v.GetString() ?? "") : "";
                    string title = attrs.TryGetProperty("canonicalTitle", out var t) ? (t.GetString() ?? "") : "";

                    string label = $"Ch. {num}";
                    if (!string.IsNullOrEmpty(vol)) label = $"Vol. {vol} " + label;
                    if (!string.IsNullOrEmpty(title)) label += " - " + title;

                    chapters.Add(new ChapterInfo
                    {
                        ChapterId = id,
                        Label = label,
                        Number = num,
                        Pages = 0 // Kitsu doesn't expose page images; handled in reader
                    });
                }
            }
            catch { }
            return chapters.OrderBy(c => c.Number).ToList();
        }

        // Kitsu chapters have no page images; this method is a stub kept for
        // interface compatibility — the reader will show a note directing the user
        // to read on the Kitsu website.
        public static Task<(string, string, List<string>)> GetChapterPagesAsync(string chapterId)
            => Task.FromResult(("", "", new List<string>()));

        public static Task<Image?> GetPageImageAsync(string a, string b, string c)
            => Task.FromResult<Image?>(null);

        public static async Task<bool> ProbeAsync()
        {
            try
            {
                using var doc = await GetAsync($"{Base}/manga?page[limit]=1");
                Online = true;
                LastBlockReason = "";
                return true;
            }
            catch (Exception ex)
            {
                Online = false;
                LastBlockReason = ex.Message;
                return false;
            }
        }

        // No-op — Kitsu doesn't need cookie injection.
        public static void ApplyClearanceCookies(string c, string u) { }

        /// <summary>Stable web URL for reading the title on Kitsu.</summary>
        public static string WebLink(BookInfo book)
        {
            return string.IsNullOrEmpty(book.UrlSlug)
                ? $"https://kitsu.io/search?query={Uri.EscapeDataString(book.Title)}"
                : $"https://kitsu.io/manga/{book.UrlSlug}";
        }

        // ── statistics (ratings) ──────────────────────────────────────────────

        public static async Task<Dictionary<string, double>> GetRatingsAsync(IEnumerable<string> ids)
        {
            // averageRating is already on each manga object from the list endpoints.
            return new Dictionary<string, double>();
        }

        // ── internals ─────────────────────────────────────────────────────────

        private static async Task<List<BookInfo>> FetchListAsync(string url, bool core)
        {
            var result = new List<BookInfo>();
            try
            {
                using var doc = await GetAsync(url);
                var tasks = doc.RootElement.GetProperty("data")
                    .EnumerateArray()
                    .Select(async node =>
                    {
                        var book = ParseEntry(node);
                        if (!string.IsNullOrEmpty(book.MangaId))
                            await HydrateGenresAsync(book, book.MangaId);
                        return book;
                    });
                var books = await Task.WhenAll(tasks);
                result.AddRange(books.Where(b => !string.IsNullOrEmpty(b.Title)));
                if (core) { Online = true; LastBlockReason = ""; }
            }
            catch (Exception ex)
            {
                if (core) { Online = false; LastBlockReason = ex.Message; }
            }
            return result;
        }

        private static async Task<JsonDocument> GetAsync(string url)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            using var resp = await Http.SendAsync(req);
            resp.EnsureSuccessStatusCode();
            var bytes = await resp.Content.ReadAsByteArrayAsync();
            if (bytes.Length > 0 && bytes[0] == (byte)'<')
                throw new InvalidOperationException("Received HTML instead of JSON");
            return JsonDocument.Parse(bytes);
        }

        private static BookInfo ParseEntry(JsonElement node)
        {
            var book = new BookInfo { MangaId = node.GetProperty("id").GetString() ?? "" };
            if (!node.TryGetProperty("attributes", out var a)) return book;

            book.Title = a.TryGetProperty("canonicalTitle", out var t) ? (t.GetString() ?? "") : "";
            if (string.IsNullOrEmpty(book.Title) && a.TryGetProperty("titles", out var titles))
            {
                foreach (var p in titles.EnumerateObject())
                {
                    var v = p.Value.GetString();
                    if (!string.IsNullOrEmpty(v)) { book.Title = v; break; }
                }
            }

            book.Description = a.TryGetProperty("synopsis", out var syn) ? (syn.GetString() ?? "") : "";
            book.Status = a.TryGetProperty("status", out var st) ? (st.GetString() ?? "") : "";
            book.UrlSlug = a.TryGetProperty("slug", out var sl) ? (sl.GetString() ?? "") : "";

            if (a.TryGetProperty("startDate", out var sd))
            {
                var dateStr = sd.GetString() ?? "";
                if (dateStr.Length >= 4) book.Year = dateStr[..4];
            }

            if (a.TryGetProperty("posterImage", out var img))
            {
                // Prefer medium (smaller download), fall back to small then original.
                book.CoverFileName =
                    (img.TryGetProperty("medium", out var m) ? m.GetString() : null) ??
                    (img.TryGetProperty("small", out var s) ? s.GetString() : null) ??
                    (img.TryGetProperty("original", out var o) ? o.GetString() : null) ??
                    "";
            }

            if (a.TryGetProperty("averageRating", out var ar) && ar.ValueKind == JsonValueKind.String)
            {
                if (double.TryParse(ar.GetString(), out double rating))
                    book.Genres.Add($"★ {rating:F1}"); // include rating as a pseudo-genre for display
            }

            return book;
        }

        /// <summary>
        /// Fetches the category (genre) list for a manga from Kitsu and adds them to the
        /// BookInfo. Results are cached so repeated card creation doesn't re-fetch.
        /// </summary>
        private static async Task HydrateGenresAsync(BookInfo book, string kitsuId)
        {
            if (_genreCache.TryGetValue(kitsuId, out var cached))
            {
                book.Genres = cached;
                return;
            }

            try
            {
                using var doc = await GetAsync($"{Base}/manga/{kitsuId}/categories?page[limit]=10");
                var genres = doc.RootElement.GetProperty("data")
                    .EnumerateArray()
                    .Select(node => node.TryGetProperty("attributes", out var a) &&
                                    a.TryGetProperty("title", out var t)
                        ? (t.GetString() ?? "")
                        : "")
                    .Where(g => !string.IsNullOrEmpty(g))
                    .ToList();
                _genreCache[kitsuId] = genres;
                book.Genres = genres;
            }
            catch
            {
                // Genres are optional; leave the list empty rather than failing.
            }
        }
    }
}
