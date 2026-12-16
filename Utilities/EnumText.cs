using System;
using System.Text.RegularExpressions;

namespace EquipCheckoutMaintenance_System.Utilities
{
    /// <summary>Converts between enum names (CheckedOut) and screen text (Checked Out).</summary>
    public static class EnumText
    {
        public static string ToDisplay(Enum value)
        {
            // Put a space before every capital letter except the first.
            return Regex.Replace(value.ToString(), "(?<!^)([A-Z])", " $1");
        }

        public static T Parse<T>(string displayText) where T : struct
        {
            return (T)Enum.Parse(typeof(T), displayText.Replace(" ", string.Empty));
        }
    }
}
