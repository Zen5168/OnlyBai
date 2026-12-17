namespace Hachimi.Services
{
    /// <summary>
    /// No-op stub kept for compile compatibility. Cloudflare bypass is no longer
    /// needed because the app now uses the Kitsu.io API which has no bot protection.
    /// </summary>
    public static class CloudflareSolver
    {
        public static Task EnsureClearedAsync() => Task.CompletedTask;
    }
}
