using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Facade that forwards all calls to KitsuService (kitsu.io API).
    /// All existing callers throughout the app reference MangaDexService by name;
    /// this alias means no call sites need touching.
    /// </summary>
    public static class MangaDexService
    {
        public static bool Online => KitsuService.Online;
        public static string LastBlockReason => KitsuService.LastBlockReason;

        public static void ApplyClearanceCookies(string c, string u)
            => KitsuService.ApplyClearanceCookies(c, u);

        public static Task<bool> ProbeAsync()
            => KitsuService.ProbeAsync();

        public static Task<List<BookInfo>> SearchAsync(
            string query, int limit = 24, string? status = null, string? tagId = null)
            => KitsuService.SearchAsync(query, limit, status, tagId);

        public static Task<List<BookInfo>> GetPopularAsync(int limit = 12, int offset = 0)
            => KitsuService.GetPopularAsync(limit, offset);

        public static Task<List<BookInfo>> GetLatestAsync(int limit = 12, int offset = 0)
            => KitsuService.GetLatestAsync(limit, offset);

        public static Task<BookInfo?> GetBookAsync(string id)
            => KitsuService.GetBookAsync(id);

        public static Task<Dictionary<string, double>> GetRatingsAsync(IEnumerable<string> ids)
            => KitsuService.GetRatingsAsync(ids);

        public static Task<List<BookInfo>> GetByGenreAsync(string tagId, int limit = 10)
            => KitsuService.GetByGenreAsync(tagId, limit);

        public static Task<Dictionary<string, string>> GetGenresAsync()
            => KitsuService.GetGenresAsync();

        public static Task<Image?> GetCoverAsync(BookInfo book)
            => KitsuService.GetCoverAsync(book);

        public static Task PrefetchCoversAsync()
            => KitsuService.PrefetchCoversAsync();

        public static Task<List<ChapterInfo>> GetChaptersAsync(string id)
            => KitsuService.GetChaptersAsync(id);

        public static Task<(string, string, List<string>)> GetChapterPagesAsync(string id)
            => KitsuService.GetChapterPagesAsync(id);

        public static Task<Image?> GetPageImageAsync(string a, string b, string c)
            => KitsuService.GetPageImageAsync(a, b, c);

        public static string WebLink(BookInfo book)
            => KitsuService.WebLink(book);
    }
}
