namespace Hachimi.Services
{
    internal sealed class AuthSession
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public long ExpiresAtUnix { get; set; }
        public string UserId { get; set; } = "";
        public string Username { get; set; } = "";

        public bool IsExpiredOrNearExpiry =>
            DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= ExpiresAtUnix - 60;
    }

    internal sealed class AuthResult
    {
        public bool Success { get; init; }
        public string? Error { get; init; }

        public static AuthResult Ok() => new() { Success = true };
        public static AuthResult Fail(string error) => new() { Success = false, Error = error };
    }
}
