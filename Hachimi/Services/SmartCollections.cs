using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>Refreshes rule-based (smart) collections from the MangaDex catalog.</summary>
    public static class SmartCollections
    {
        /// <summary>
        /// Re-evaluates a smart collection's rule and replaces its entries with fresh
        /// results. Manual collections are left untouched.
        /// </summary>
        public static async Task EnsureFreshAsync(CollectionItem collection)
        {
            if (!collection.IsSmart) return;

            var tagMap = await MangaDexService.GetGenresAsync();
            tagMap.TryGetValue(collection.RuleGenre ?? "", out var tagId);

            List<BookInfo> books;
            if (tagId != null)
            {
                books = await MangaDexService.GetByGenreAsync(tagId, 24);
            }
            else
            {
                books = await MangaDexService.GetPopularAsync(24);
                if (!string.IsNullOrEmpty(collection.RuleGenre))
                    books = books.Where(b => b.Genres.Contains(collection.RuleGenre, StringComparer.OrdinalIgnoreCase)).ToList();
            }

            string status = collection.RuleStatus ?? "";
            if (!string.IsNullOrEmpty(status) && status != "Any")
                books = books.Where(b => status.Equals(b.Status, StringComparison.OrdinalIgnoreCase)).ToList();

            books = books.Take(12).ToList();
            foreach (var book in books)
                AppStore.SaveBook(book);

            collection.BookIds = books.Select(b => b.MangaId).ToList();
            AppStore.Save();
        }
    }
}
