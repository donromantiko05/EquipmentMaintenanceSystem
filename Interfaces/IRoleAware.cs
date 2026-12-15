using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Interfaces
{
    /// <summary>
    /// Implemented by screens that show or hide controls for the logged-in user.
    /// The screen asks the user object what it may do (for example user.CanManageEquipment).
    /// </summary>
    public interface IRoleAware
    {
        void ApplyAccess(User user);
    }
}
