using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Local persistence for accounts, collections, favorites, bookmarks and reading
    /// progress. Data lives in %AppData%\Hachimi\data.json. Book snapshots coming from
    /// the MangaDex API are cached alongside so saved views can render offline.
    /// </summary>
    public static class AppStore
    {
        private static readonly string Dir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hachimi");
        private static readonly string DataFile = Path.Combine(Dir, "data.json");

        public static AppData Data { get; private set; } = new();
        public static UserAccount? CurrentUser { get; private set; }

        static AppStore() => Load();

        public static void Load()
        {
            try
            {
                if (File.Exists(DataFile))
                {
                    Data = JsonSerializer.Deserialize<AppData>(File.ReadAllText(DataFile)) ?? new AppData();
                }
            }
            catch
            {
                Data = new AppData();
            }
        }

        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(Dir);
                File.WriteAllText(DataFile, JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // Persistence is best-effort; never crash the UI over a failed save.
            }
        }

        // ---------- accounts / session ----------

        private static string Hash(string salt, string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + password));
            return Convert.ToHexString(bytes);
        }

        public static bool TrySignUp(string username, string password, out string error)
        {
            error = "";
            username = username.Trim();

            if (username.Length < 3) { error = "Username must be at least 3 characters."; return false; }
            if (password.Length < 4) { error = "Password must be at least 4 characters."; return false; }
            if (Data.Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            { error = "That username is already taken."; return false; }

            var salt = Guid.NewGuid().ToString("N");
            Data.Users.Add(new UserAccount
            {
                Username = username,
                Salt = salt,
                PasswordHash = Hash(salt, password)
            });
            Save();
            return true;
        }

        public static bool TryLogIn(string username, string password, out string error)
        {
            error = "";
            var user = Data.Users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
            if (user == null) { error = "No account found with that username."; return false; }
            if (user.PasswordHash != Hash(user.Salt, password)) { error = "Incorrect password."; return false; }

            CurrentUser = user;
            return true;
        }

        /// <summary>Stores or clears the remembered-login session for this machine.</summary>
        public static void SetSession(string username, bool remember)
        {
            Data.LastUser = remember ? username.Trim() : "";
            Save();
        }

        public static bool HasSession =>
            !string.IsNullOrEmpty(Data.LastUser) &&
            Data.Users.Any(u => u.Username.Equals(Data.LastUser, StringComparison.OrdinalIgnoreCase));

        /// <summary>Resumes the remembered account, if any. Returns false when none exists.</summary>
        public static bool ResumeSession()
        {
            if (!HasSession) return false;
            CurrentUser = Data.Users.First(u => u.Username.Equals(Data.LastUser, StringComparison.OrdinalIgnoreCase));
            return true;
        }

        public static void ClearSession()
        {
            Data.LastUser = "";
            Save();
        }

        // ---------- theme ----------

        public static bool ThemeLight
        {
            get => Data.ThemeLight;
            set { Data.ThemeLight = value; Save(); }
        }

        // ---------- book snapshots ----------

        public static void SaveBook(BookInfo book)
        {
            if (string.IsNullOrEmpty(book.MangaId)) return;
            Data.BookCache[book.MangaId] = book;
            Save();
        }

        public static BookInfo? GetBook(string mangaId)
            => Data.BookCache.TryGetValue(mangaId, out var book) ? book : null;

        // ---------- reading progress ----------

        public static void SaveProgress(string mangaId, string chapterId, string chapterLabel, int page)
        {
            if (string.IsNullOrEmpty(mangaId)) return;
            Data.ReadingProgress[mangaId] = new ReadingProgressEntry
            {
                MangaId = mangaId,
                ChapterId = chapterId,
                ChapterLabel = chapterLabel,
                Page = page,
                UpdatedAt = DateTime.UtcNow
            };
            Save();
        }

        public static ReadingProgressEntry? GetProgress(string mangaId)
            => Data.ReadingProgress.TryGetValue(mangaId, out var entry) ? entry : null;

        /// <summary>Most recently read titles, newest first.</summary>
        public static List<string> RecentReadingIds(int count)
            => Data.ReadingProgress.Values
                .OrderByDescending(p => p.UpdatedAt)
                .Take(count)
                .Select(p => p.MangaId)
                .ToList();

        // ---------- collections ----------

        public static IReadOnlyList<CollectionItem> Collections => Data.Collections;

        public static CollectionItem AddCollection(string name, string description)
        {
            var item = new CollectionItem { Name = name.Trim(), Description = description.Trim() };
            Data.Collections.Add(item);
            Save();
            return item;
        }

        public static void SetCollectionRule(CollectionItem item, bool isSmart, string genre, string status)
        {
            item.IsSmart = isSmart;
            item.RuleGenre = genre ?? "";
            item.RuleStatus = status ?? "";
            Save();
        }

        public static void UpdateCollection(string id, string name, string description)
        {
            var item = Data.Collections.FirstOrDefault(c => c.Id == id);
            if (item == null) return;
            item.Name = name.Trim();
            item.Description = description.Trim();
            Save();
        }

        public static void DeleteCollection(string id)
        {
            var item = Data.Collections.FirstOrDefault(c => c.Id == id);
            if (item == null) return;
            Data.Collections.Remove(item);
            Save();
        }

        public static bool AddBookToCollection(string collectionId, BookInfo book)
        {
            var item = Data.Collections.FirstOrDefault(c => c.Id == collectionId);
            if (item == null) return false;

            SaveBook(book);
            if (item.BookIds.Contains(book.MangaId)) return false;

            item.BookIds.Add(book.MangaId);
            Save();
            return true;
        }

        public static void RemoveBookFromCollection(string collectionId, string mangaId)
        {
            var item = Data.Collections.FirstOrDefault(c => c.Id == collectionId);
            if (item == null) return;
            item.BookIds.Remove(mangaId);
            Save();
        }

        // ---------- favorites / bookmarks ----------

        public static bool IsFavorite(string mangaId) => Data.FavoriteIds.Contains(mangaId);
        public static bool IsBookmarked(string mangaId) => Data.BookmarkIds.Contains(mangaId);

        public static bool ToggleFavorite(BookInfo book)
        {
            SaveBook(book);
            if (Data.FavoriteIds.Remove(book.MangaId)) { Save(); return false; }
            Data.FavoriteIds.Add(book.MangaId);
            Save();
            return true;
        }

        public static bool ToggleBookmark(BookInfo book)
        {
            SaveBook(book);
            if (Data.BookmarkIds.Remove(book.MangaId)) { Save(); return false; }
            Data.BookmarkIds.Add(book.MangaId);
            Save();
            return true;
        }

        public static List<BookInfo> FavoriteBooks()
            => Data.FavoriteIds.Select(GetBook).Where(b => b != null).Cast<BookInfo>().ToList();

        public static List<BookInfo> BookmarkBooks()
            => Data.BookmarkIds.Select(GetBook).Where(b => b != null).Cast<BookInfo>().ToList();

        // ---------- library import / export ----------

        public static void Export(string path)
        {
            File.WriteAllText(path, JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true }));
        }

        /// <summary>Merges a previously exported library file into the current one.</summary>
        public static (int users, int collections, int books) Import(string path)
        {
            var imported = JsonSerializer.Deserialize<AppData>(File.ReadAllText(path)) ?? new AppData();

            foreach (var user in imported.Users)
            {
                if (!Data.Users.Any(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase)))
                    Data.Users.Add(user);
            }

            foreach (var collection in imported.Collections)
            {
                var existing = Data.Collections.FirstOrDefault(c => c.Id == collection.Id);
                if (existing == null) Data.Collections.Add(collection);
                else existing.BookIds = existing.BookIds.Union(collection.BookIds).ToList();
            }

            Data.FavoriteIds = Data.FavoriteIds.Union(imported.FavoriteIds).ToList();
            Data.BookmarkIds = Data.BookmarkIds.Union(imported.BookmarkIds).ToList();

            foreach (var pair in imported.BookCache)
                Data.BookCache.TryAdd(pair.Key, pair.Value);

            foreach (var pair in imported.ReadingProgress)
                Data.ReadingProgress.TryAdd(pair.Key, pair.Value);

            Save();
            return (imported.Users.Count, imported.Collections.Count, imported.BookCache.Count);
        }
    }
}
