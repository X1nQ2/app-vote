using System;
using System.Windows.Forms;

namespace Voting
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Db.Init();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Голосование — ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                User user;
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                    user = login.CurrentUser;
                }

                bool logout;
                using (MainForm main = new MainForm(user))
                {
                    main.ShowDialog();
                    logout = main.LogoutRequested;
                }

                if (!logout) break;
            }
        }
    }
}
