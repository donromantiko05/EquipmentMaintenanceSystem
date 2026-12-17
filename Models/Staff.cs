using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Anak sa User. Ang Staff moproseso sa checkout ug return, pero dili siya maka-approve og borrower.
    /// <summary>
    /// Staff: registers borrowers, processes checkouts and returns, reports problems.
    /// Approving accounts and answering borrower requests is done by the Admin.
    /// </summary>
    public class Staff : User
    {
        public Staff(int userId, string username, string fullName, bool isActive)
            : base(userId, username, fullName, isActive)
        {
        }

        public override UserRole Role
        {
            get { return UserRole.Staff; }
        }

        public override bool CanAccess(AppModule module)
        {
            return module != AppModule.UsersSettings
                && module != AppModule.Requests
                && module != AppModule.Profile;
        }

        public override List<QuickAction> GetQuickActions()
        {
            return new List<QuickAction>
            {
                QuickAction.ReviewBorrowers,
                QuickAction.AddBorrower,
                QuickAction.CreateMaintenanceRequest
            };
        }

        public override bool CanViewEquipmentHistory
        {
            get { return true; }
        }

        public override bool CanProcessCheckouts
        {
            get { return true; }
        }

        public override bool CanChangeBorrowerStanding
        {
            get { return true; }
        }
    }
}
