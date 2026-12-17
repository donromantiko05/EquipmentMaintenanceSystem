using System.Collections.Generic;
using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    // BISAYA: Anak sa User. Ang Admin makasulod sa tanan, gawas sa My Profile nga para ra sa borrower.
    /// <summary>Admin / Equipment Manager: may use every screen and action,
    /// except My Profile, which only borrowers have.</summary>
    public class Admin : User
    {
        public Admin(int userId, string username, string fullName, bool isActive)
            : base(userId, username, fullName, isActive)
        {
        }

        public override UserRole Role
        {
            get { return UserRole.Admin; }
        }

        public override bool CanAccess(AppModule module)
        {
            return module != AppModule.Profile;
        }

        public override List<QuickAction> GetQuickActions()
        {
            return new List<QuickAction>
            {
                QuickAction.AddEquipment,
                QuickAction.ApproveBorrowers,
                QuickAction.GenerateReport,
                QuickAction.TestMode
            };
        }

        public override bool CanManageEquipment
        {
            get { return true; }
        }

        public override bool CanViewEquipmentHistory
        {
            get { return true; }
        }

        public override bool CanProcessCheckouts
        {
            get { return true; }
        }

        public override bool CanManageMaintenance
        {
            get { return true; }
        }

        public override bool CanReviewIssues
        {
            get { return true; }
        }

        public override bool CanChangeBorrowerStanding
        {
            get { return true; }
        }

        public override bool CanApproveBorrowers
        {
            get { return true; }
        }

        public override bool CanRespondToRequests
        {
            get { return true; }
        }

        public override bool CanUseTestMode
        {
            get { return true; }
        }
    }
}
