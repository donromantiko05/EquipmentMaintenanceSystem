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

            BorrowerRepository borrowerRepository = new BorrowerRepository(connectionFactory);
            BorrowerManager borrowerManager = new BorrowerManager(borrowerRepository);
            BorrowerRequestRepository requestRepository = new BorrowerRequestRepository(connectionFactory);
            BorrowerRequestManager requestManager =
                new BorrowerRequestManager(requestRepository, borrowerRepository);

            EquipmentRepository equipmentRepository = new EquipmentRepository(connectionFactory);
            BookingRepository bookingRepository = new BookingRepository(connectionFactory);
            EquipmentManager equipmentManager = new EquipmentManager(
                equipmentRepository,
                new CategoryRepository(connectionFactory),
                new LocationRepository(connectionFactory),
                bookingRepository);

            AvailabilityChecker availabilityChecker =
                new AvailabilityChecker(equipmentRepository, bookingRepository);
            ReservationRepository reservationRepository = new ReservationRepository(connectionFactory);
            ReservationManager reservationManager = new ReservationManager(
                reservationRepository, equipmentRepository, borrowerRepository, availabilityChecker);
            CheckoutRepository checkoutRepository = new CheckoutRepository(connectionFactory);
            CheckoutManager checkoutManager = new CheckoutManager(
                checkoutRepository, reservationRepository,
                equipmentRepository, borrowerRepository, availabilityChecker);
            ReturnRepository returnRepository = new ReturnRepository(connectionFactory);
            ReturnManager returnManager = new ReturnManager(
                returnRepository, checkoutRepository, equipmentRepository, bookingRepository);
            MaintenanceRepository maintenanceRepository = new MaintenanceRepository(connectionFactory);
            MaintenanceManager maintenanceManager = new MaintenanceManager(
                maintenanceRepository, equipmentRepository, bookingRepository, returnRepository);
            ReportManager reportManager = new ReportManager(
                equipmentRepository, checkoutRepository, reservationRepository, returnRepository,
                maintenanceRepository, borrowerRepository, requestRepository);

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

                using (MainForm mainForm = new MainForm(currentUser, userManager, borrowerManager,
                    requestManager, equipmentManager, reservationManager, checkoutManager, returnManager,
                    maintenanceManager, reportManager))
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
