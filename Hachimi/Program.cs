namespace Hachimi.Forms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point of the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Resume a remembered session when present; otherwise show the auth screen.
            Form first = Hachimi.Services.AppStore.ResumeSession() ? new Home() : new LogIn();
            Application.Run(new Hachimi.Services.AppFlow(first));
        }
    }
}
