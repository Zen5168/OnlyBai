using Hachimi.Services;

namespace Hachimi.Forms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            AuthService auth = AuthService.Instance;

            // Skip the login screen if a saved session is still valid.
            bool restored = Task.Run(auth.TryRestoreSessionAsync).GetAwaiter().GetResult();

            if (!restored)
            {
                // Login/SignUp close each other, so this returns once either one finishes.
                using var login = new LogIn();
                Application.Run(login);

                // Window was closed without logging in: exit the app.
                if (!auth.IsSignedIn) return;
            }

            Application.Run(new Browse());
        }
    }
}
