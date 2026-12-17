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
        // BISAYA: GIUNSA PAGDAGAN ANG TIBUOK SYSTEM (flow of data)
        //   Forms / Views  ->  Services (managers)  ->  Data (repositories)  ->  SQL Server
        //   Forms/Views = mao ni ang makita ug ma-click sa user. Walay SQL diri.
        //   Services    = diri ang tanang business rules (kinsa ang pwede ug unsa ang bawal).
        //   Data        = diri ra ang SQL. Kini ang mobasa ug mo-save sa database.
        //   Models      = mga object (Equipment, User, Checkout) nga ipasa-pasa sa mga layer.
        //   Para makita ang usa ka kompleto nga ehemplo (checkout), pangitaa ang "FLOW 1" hangtod "FLOW 7"
        //   gamit ang Ctrl+Shift+F.
        /// <summary>
        /// The main entry point for the application.
        /// Flow: Login screen -> Main shell -> (Logout) -> Login screen.
        /// This is also the composition root: repositories and managers are
        /// created once here and passed into the forms that need them.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // BISAYA: Kung naay error nga walay nakasalo, mensahe ra ang mogawas. Dili mo-crash ang app.
            // Show a friendly message instead of crashing on errors nobody caught.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ErrorReporter.Show(e.Exception);
            AppDomain.CurrentDomain.UnhandledException +=
                (sender, e) => ErrorReporter.Show(e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // BISAYA: Kausa ra himoon ang connectionFactory, unya gamiton sa tanang repository.
            DbConnectionFactory connectionFactory = new DbConnectionFactory();
            UserRepository userRepository = new UserRepository(connectionFactory);
            // BISAYA: SOLID - D (Dependency Injection): ang manager dili mohimo sa iyang kaugalingong repository.
            //   Ihatag ra kini pinaagi sa constructor. Pareho ni sa tanang manager sa ubos.
            //   Tinuoray lang: class pa ang gihatag diri, dili interface, busa dili pa kompleto ang D niining
            //   bahina.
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

            // BISAYA: Balik-balik ni: Login -> Main window -> Logout -> balik sa Login.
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
