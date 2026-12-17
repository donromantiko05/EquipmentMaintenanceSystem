using System;

namespace EquipCheckoutMaintenance_System.Utilities
{
    // BISAYA: Kung naay rule nga nalapas, i-throw ni sa manager o model.
    //   Saluon ni sa form (catch) ug ipakita ang mensahe sa MessageBox. Walay ma-save.
    /// <summary>
    /// Thrown by managers when an action breaks a business rule.
    /// The message is written for the user; forms show it in a MessageBox.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message)
            : base(message)
        {
        }
    }
}
