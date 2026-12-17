namespace Hachimi.Models
{
    /// <summary>Snapshot of a manga as returned by the MangaDex API.</summary>
    public class BookInfo
    {
        public string MangaId { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string CoverFileName { get; set; } = "";
        public string Author { get; set; } = "";
        public string Year { get; set; } = "";
        public string Status { get; set; } = "";
        public string UrlSlug { get; set; } = "";
        public List<string> Genres { get; set; } = new();
    }

    /// <summary>One chapter of a manga as listed by the feed endpoint.</summary>
    public class ChapterInfo
    {
        public string ChapterId { get; set; } = "";
        public string Label { get; set; } = "";
        public double Number { get; set; }
        public int Pages { get; set; }
    }

    /// <summary>Where the user stopped reading a given title.</summary>
    public class ReadingProgressEntry
    {
        public string MangaId { get; set; } = "";
        public string ChapterId { get; set; } = "";
        public string ChapterLabel { get; set; } = "";
        public int Page { get; set; } = 1;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class UserAccount
    {
        public string Username { get; set; } = "";
        public string Salt { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }

    public class CollectionItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<string> BookIds { get; set; } = new();

        // Smart collections auto-fill from a saved rule instead of manual entries.
        public bool IsSmart { get; set; }
        public string RuleGenre { get; set; } = "";
        public string RuleStatus { get; set; } = "";
    }

    /// <summary>Everything persisted between runs.</summary>
    public class AppData
    {
        public List<UserAccount> Users { get; set; } = new();
        public List<CollectionItem> Collections { get; set; } = new();
        public List<string> FavoriteIds { get; set; } = new();
        public List<string> BookmarkIds { get; set; } = new();
        public Dictionary<string, BookInfo> BookCache { get; set; } = new();
        public Dictionary<string, ReadingProgressEntry> ReadingProgress { get; set; } = new();
        public string LastUser { get; set; } = "";
        public bool ThemeLight { get; set; }
    }
}
