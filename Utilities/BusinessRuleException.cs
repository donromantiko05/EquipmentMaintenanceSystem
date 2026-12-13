using System;

namespace EquipCheckoutMaintenance_System.Utilities
{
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
