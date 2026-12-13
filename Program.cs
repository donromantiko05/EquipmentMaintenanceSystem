using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Data;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// Flow: Login screen -> Main shell -> (Logout) -> Login screen.
        /// This is also the composition root: repositories and managers are
        /// created once here and passed into the forms that need them.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Show a friendly message instead of crashing on errors nobody caught.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ErrorReporter.Show(e.Exception);
            AppDomain.CurrentDomain.UnhandledException +=
                (sender, e) => ErrorReporter.Show(e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DbConnectionFactory connectionFactory = new DbConnectionFactory();
            UserRepository userRepository = new UserRepository(connectionFactory);
            UserManager userManager = new UserManager(userRepository);

            // A brand-new database has no users, so create the default Admin (see README.md).
            try
            {
                userManager.EnsureDefaultAdmin();
            }
            catch (SqlException ex)
            {
                ErrorReporter.Show(ex);
                return;
            }

            while (true)
            {
                User currentUser;

                using (LoginForm loginForm = new LoginForm(userManager))
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }

                    currentUser = loginForm.AuthenticatedUser;
                }

                using (MainForm mainForm = new MainForm(currentUser))
                {
                    Application.Run(mainForm);

                    Session.End();
                    if (!mainForm.LogoutRequested)
                    {
                        return;
                    }
                }
            }
        }
    }
}
