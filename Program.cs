using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// UI flow only: Login screen -> Main shell -> (Logout) -> Login screen.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                string userName;
                string role;

                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    userName = loginForm.DisplayUserName;
                    role = loginForm.SelectedRole;
                }

                using (MainForm mainForm = new MainForm(userName, role))
                {
                    Application.Run(mainForm);

                    if (!mainForm.LogoutRequested)
                    {
                        return;
                    }
                }
            }
        }
    }
}
