using System;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Utilities
{
    // BISAYA: Diri mokuha og petsa ug oras ang tanang rules, dili sa DateTime.Now.
    //   Tungod ani, mahimo nga mag-Test Mode: magpakaaron-ingnon nga lain nga petsa karon.
    /// <summary>
    /// The date and time every rule uses. Normally this is the real clock. In test mode the Admin
    /// picks a date to pretend it is, for example to see an overdue item without waiting for it.
    /// The date is only kept in memory, so closing the app always turns test mode off.
    /// </summary>
    public static class AppClock
    {
        /// <summary>The date to pretend it is, or null when test mode is off.</summary>
        private static DateTime? pretendNow;

        public static bool IsTestMode
        {
            get { return pretendNow.HasValue; }
        }

        /// <summary>The real time, or in test mode the chosen date and time, which stands still.</summary>
        public static DateTime Now
        {
            get { return pretendNow ?? DateTime.Now; }
        }

        public static DateTime Today
        {
            get { return Now.Date; }
        }

        /// <summary>Admin: turns test mode on, or changes its date.</summary>
        public static void TurnOn(User actor, DateTime date)
        {
            if (actor == null || !actor.CanUseTestMode)
            {
                throw new BusinessRuleException("Your account is not allowed to do this.");
            }

            pretendNow = date;
        }

        /// <summary>Back to the real clock. Anyone may do this, because it only restores the normal state.</summary>
        public static void TurnOff()
        {
            pretendNow = null;
        }
    }
}
