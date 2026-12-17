using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Local persistence for accounts, collections, favorites and bookmarks.
    /// Data lives in %AppData%\Hachimi\data.json. Book snapshots coming from the
    /// MangaDex API are cached alongside so saved views can render offline.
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

        // ---------- accounts ----------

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

        // ---------- book snapshots ----------

        public static void SaveBook(BookInfo book)
        {
            if (string.IsNullOrEmpty(book.MangaId)) return;
            Data.BookCache[book.MangaId] = book;
            Save();
        }

        public static BookInfo? GetBook(string mangaId)
            => Data.BookCache.TryGetValue(mangaId, out var book) ? book : null;

        // ---------- collections ----------

        public static IReadOnlyList<CollectionItem> Collections => Data.Collections;

        public static CollectionItem AddCollection(string name, string description)
        {
            var item = new CollectionItem { Name = name.Trim(), Description = description.Trim() };
            Data.Collections.Add(item);
            Save();
            return item;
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
    }
}
