using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Hachimi.Models;

namespace Hachimi.Services
{
    /// <summary>
    /// Persistence split across two layers:
    ///   - data.json          accounts, remembered session and theme (machine-global)
    ///   - library-<user>.json collections, favorites, bookmarks, book snapshots
    ///                        and reading progress, scoped per account
    /// The first account to log in on this machine inherits the legacy shared
    /// library exactly once, tracked by a marker file; later accounts start empty.
    /// </summary>
    public static class AppStore
    {
        private static readonly string Dir =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hachimi");
        private static readonly string AccountsFile = Path.Combine(Dir, "data.json");
        private static readonly string MigrationFlag = Path.Combine(Dir, "library.migrated.flag");
        private static string _libraryFile = "";

        public static AppData Data { get; private set; } = new();
        public static UserAccount? CurrentUser { get; private set; }

        static AppStore()
        {
            LoadAccounts();
        }

        // ---------- file plumbing ----------

        private static string LibraryFileFor(string username)
        {
            StringBuilder safe = new();
            foreach (char c in username.Trim().ToLowerInvariant())
                safe.Append(char.IsLetterOrDigit(c) || c == '_' || c == '-' ? c : '_');
            if (safe.Length == 0) safe.Append('u');
            return Path.Combine(Dir, $"library-{safe}.json");
        }

        private static void Ensure(AppData data)
        {
            data.Users ??= new();
            data.Collections ??= new();
            data.FavoriteIds ??= new();
            data.BookmarkIds ??= new();
            data.BookCache ??= new();
            data.ReadingProgress ??= new();
        }

        private static void LoadAccounts()
        {
            try
            {
                if (File.Exists(AccountsFile))
                    Data = JsonSerializer.Deserialize<AppData>(File.ReadAllText(AccountsFile)) ?? new AppData();
            }
            catch
            {
                Data = new AppData();
            }
            Ensure(Data);
        }

        private static void PersistAccounts()
        {
            try
            {
                AppData accounts;
                try
                {
                    accounts = File.Exists(AccountsFile)
                        ? JsonSerializer.Deserialize<AppData>(File.ReadAllText(AccountsFile)) ?? new AppData()
                        : new AppData();
                }
                catch { accounts = new AppData(); }
                Ensure(accounts);

                accounts.Users = Data.Users;
                accounts.LastUser = Data.LastUser;
                accounts.ThemeLight = Data.ThemeLight;

                Directory.CreateDirectory(Dir);
                File.WriteAllText(AccountsFile,
                    JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // Persistence is best-effort; never crash the UI over a failed save.
            }
        }

        /// <summary>Loads (or initializes) the signed-in account's library file.</summary>
        private static void LoadLibraryFor(string username)
        {
            string path = LibraryFileFor(username);
            var library = new AppData();

            bool existed = File.Exists(path);
            if (existed)
            {
                try { library = JsonSerializer.Deserialize<AppData>(File.ReadAllText(path)) ?? new AppData(); }
                catch { library = new AppData(); }
            }
            Ensure(library);

            if (!existed && !File.Exists(MigrationFlag) && File.Exists(AccountsFile))
            {
                // One-time inheritance of the legacy shared library.
                try
                {
                    var legacy = JsonSerializer.Deserialize<AppData>(File.ReadAllText(AccountsFile)) ?? new AppData();
                    Ensure(legacy);
                    if (legacy.Collections.Count > 0 || legacy.FavoriteIds.Count > 0 ||
                        legacy.BookmarkIds.Count > 0 || legacy.BookCache.Count > 0 ||
                        legacy.ReadingProgress.Count > 0)
                    {
                        library.Collections = legacy.Collections;
                        library.FavoriteIds = legacy.FavoriteIds;
                        library.BookmarkIds = legacy.BookmarkIds;
                        library.BookCache = legacy.BookCache;
                        library.ReadingProgress = legacy.ReadingProgress;
                    }
                }
                catch { /* inheritance is best-effort */ }

                try { Directory.CreateDirectory(Dir); File.WriteAllText(MigrationFlag, DateTime.UtcNow.ToString("o")); }
                catch { }
            }

            // Account-scoped fields keep coming from the global store.
            library.Users = Data.Users;
            library.LastUser = Data.LastUser;
            library.ThemeLight = Data.ThemeLight;

            Data = library;
            _libraryFile = path;
            Save();
        }

        /// <summary>Swaps the active library after authentication resolved the user.</summary>
        public static void SwitchUser(string username)
        {
            LoadLibraryFor(username);
        }

        public static void Save()
        {
            try
            {
                if (!string.IsNullOrEmpty(_libraryFile))
                {
                    Directory.CreateDirectory(Dir);
                    File.WriteAllText(_libraryFile,
                        JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true }));
                }
            }
            catch { /* best-effort */ }
            PersistAccounts();
        }

        public static void Load()
        {
            LoadAccounts();
            if (CurrentUser != null)
                LoadLibraryFor(CurrentUser.Username);
        }

        // ---------- accounts / session (Supabase-backed, local fallback) ----------

        private static string Hash(string salt, string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + password));
            return Convert.ToHexString(bytes);
        }

        private static UserAccount? LocalUser(string username)
            => Data.Users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));

        /// <summary>Creates or refreshes the offline mirror for a cloud account.</summary>
        private static void EnsureLocalMirror(string username, string password)
        {
            var existing = LocalUser(username);
            var salt = existing?.Salt ?? Guid.NewGuid().ToString("N");
            var updated = new UserAccount
            {
                Username = username.Trim(),
                Salt = salt,
                PasswordHash = Hash(salt, password)
            };

            if (existing != null)
                Data.Users.Remove(existing);
            Data.Users.Add(updated);
        }

        public static bool TrySignUp(string username, string password, out string error)
        {
            error = "";
            string identity = username.Trim();

            if (!CloudAccounts.LooksLikeEmail(identity))
            { error = "Please sign up with an email address (your Gmail works)."; return false; }
            if (password.Length < 4) { error = "Password must be at least 4 characters."; return false; }
            if (Data.Users.Any(u => u.Username.Equals(identity, StringComparison.OrdinalIgnoreCase)))
            { error = "An account with that email already exists."; return false; }

            if (CloudAccounts.Enabled)
            {
                var (outcome, _) = CloudAccounts.SignUp(identity, password);
                if (outcome == "taken")
                { error = "An account with that email already exists."; return false; }
                // outcome == "exists": the email is already registered and the
                // typed password validated — treat as success; the account logs in.
                if (outcome != "" && outcome != "offline" && outcome != "exists")
                { error = "Could not create the account right now."; return false; }
            }

            var salt = Guid.NewGuid().ToString("N");
            var account = new UserAccount
            {
                Username = identity,
                Salt = salt,
                PasswordHash = Hash(salt, password)
            };
            Data.Users.Add(account);
            CurrentUser = account;
            LoadLibraryFor(identity);
            Save();
            return true;
        }

        public static bool TryLogIn(string username, string password, out string error)
        {
            error = "";

            if (CloudAccounts.Enabled)
            {
                var (outcome, _) = CloudAccounts.LogIn(username, password);

                if (outcome == "")
                {
                    EnsureLocalMirror(username, password);
                    var account = LocalUser(username);
                    if (account != null)
                    {
                        CurrentUser = account;
                        LoadLibraryFor(username);
                        Save();
                        return true;
                    }
                }
                if (outcome == "bad")
                {
                    // Fall through: the account may exist only locally.
                }
            }

            var user = LocalUser(username);
            if (user == null) { error = "No account found with that email."; return false; }
            if (user.PasswordHash != Hash(user.Salt, password)) { error = "Incorrect password."; return false; }

            CurrentUser = user;

            // Known-good local login: silently migrate the credential to Supabase.
            if (CloudAccounts.Enabled)
                _ = CloudAccounts.SignUp(username, password).outcome;

            LoadLibraryFor(username);
            Save();
            return true;
        }

        public static void SetSession(string username, bool remember)
        {
            Data.LastUser = remember ? username.Trim() : "";
            Save();
        }

        public static bool HasSession =>
            !string.IsNullOrEmpty(Data.LastUser) &&
            Data.Users.Any(u => u.Username.Equals(Data.LastUser, StringComparison.OrdinalIgnoreCase));

        public static bool ResumeSession()
        {
            if (!HasSession) return false;
            var user = Data.Users.First(u => u.Username.Equals(Data.LastUser, StringComparison.OrdinalIgnoreCase));
            CurrentUser = user;
            LoadLibraryFor(user.Username);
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

        public static (int users, int collections, int books) Import(string path)
        {
            var imported = JsonSerializer.Deserialize<AppData>(File.ReadAllText(path)) ?? new AppData();
            Ensure(imported);

            // Accounts are global; everything else merges into the active library.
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
