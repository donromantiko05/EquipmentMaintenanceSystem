using EquipCheckoutMaintenance_System.Models.Enums;

namespace EquipCheckoutMaintenance_System.Models
{
    /// <summary>
    /// Staff: registers borrowers, processes checkouts and returns, reports problems.
    /// May open every screen except Users and Settings.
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
            return module != AppModule.UsersSettings;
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
