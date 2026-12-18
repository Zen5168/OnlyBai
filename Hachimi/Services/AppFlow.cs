using Hachimi.Forms;

namespace Hachimi.Services
{
    public sealed class AppFlow : ApplicationContext
    {
        public static AppFlow? Current { get; private set; }

        public AppFlow(Form first)
        {
            Current = this;
            MainForm = first;
            first.Show();
        }

        public static void LogOut(Form closing)
        {
            var login = new LogIn();

            if (Current != null)
                Current.MainForm = login;

            login.Show();
            closing.Close();
        }
    }
}
