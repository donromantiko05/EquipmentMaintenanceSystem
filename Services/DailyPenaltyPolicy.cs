using System;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System.Services
{
    // BISAYA: Usa ka klase sa penalty nga ni-implement sa IPenaltyPolicy (Strategy pattern).
    /// <summary>A fixed amount for every late day after the free (grace) days.</summary>
    public class DailyPenaltyPolicy : IPenaltyPolicy
    {
        public const decimal MaxRate = 100000;
        public const int MaxGraceDays = 365;

        public DailyPenaltyPolicy(decimal ratePerDay, int graceDays)
        {
            if (ratePerDay < 0 || ratePerDay > MaxRate || graceDays < 0 || graceDays > MaxGraceDays)
            {
                throw new BusinessRuleException("The rate and the free days cannot be negative or too large.");
            }

            RatePerDay = ratePerDay;
            GraceDays = graceDays;
        }

        public decimal RatePerDay { get; private set; }
        public int GraceDays { get; private set; }

        public string Description
        {
            get
            {
                return RatePerDay.ToString("N2") + " per late day, first " + GraceDays +
                    (GraceDays == 1 ? " day" : " days") + " free";
            }
        }

        public decimal Calculate(int overdueDays)
        {
            // BISAYA: (late nga adlaw - libre nga adlaw) x bayad kada adlaw. Math.Max para dili mahimong negative.
            //   Ehemplo: 5 ka adlaw late, 1 ka adlaw libre, 50 kada adlaw = 4 x 50 = 200.
            return Math.Max(0, overdueDays - GraceDays) * RatePerDay;
        }
    }
}
