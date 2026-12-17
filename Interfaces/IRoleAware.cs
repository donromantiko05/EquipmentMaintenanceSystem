using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Interfaces
{
    // BISAYA: SOLID - I (Interface Segregation): gamay ra ug usa ra ang trabaho, gilain sa IRefreshable.
    //   Busa ang screen nga walay button nga tagoon (sama sa MyProfileView) dili pugson nga mo-implement
    //   niini.
    /// <summary>
    /// Implemented by screens that show or hide controls for the logged-in user.
    /// The screen asks the user object what it may do (for example user.CanManageEquipment).
    /// </summary>
    public interface IRoleAware
    {
        void ApplyAccess(User user);
    }
}
