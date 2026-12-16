using System.Security.Cryptography;
using System.Text.Json;

namespace Hachimi.Services
{
    /// Keeps the login session between app launches, encrypted with Windows DPAPI
    internal static class SessionStore
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Hachimi", "session.dat");

        public static void Save(AuthSession session)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                byte[] json = JsonSerializer.SerializeToUtf8Bytes(session);
                byte[] encrypted = ProtectedData.Protect(json, null, DataProtectionScope.CurrentUser);
                File.WriteAllBytes(FilePath, encrypted);
            }
            catch
            {
                // Not being able to remember the session must never break login.
            }
        }

        public static AuthSession? Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;
                byte[] encrypted = File.ReadAllBytes(FilePath);
                byte[] json = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                return JsonSerializer.Deserialize<AuthSession>(json);
            }
            catch
            {
                Clear();
                return null;
            }
        }

        public static void Clear()
        {
            try { if (File.Exists(FilePath)) File.Delete(FilePath); }
            catch { }
        }
    }
}
