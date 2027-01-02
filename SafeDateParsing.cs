using System;
using System.Globalization;

namespace BugFixUtilities
{
    /// <summary>
    /// Safely parses dates written in common Indian formats without
    /// depending on the server's regional settings.
    /// </summary>
    /// <remarks>
    /// Examples:
    ///   SafeDateParsing.TryParse("02/01/2027", out DateTime a); // 2 Jan 2027
    ///   SafeDateParsing.TryParse("02-01-2027", out DateTime b); // 2 Jan 2027
    ///   DateTime c = SafeDateParsing.TryParseOrDefault("2027-01-02", DateTime.Today);
    /// </remarks>
    public static class SafeDateParsing
    {
        private static readonly string[] SupportedFormats =
        {
            "dd/MM/yyyy",
            "dd-MM-yyyy",
            "yyyy-MM-dd"
        };

        /// <summary>
        /// Tries to parse <paramref name="value"/> using one of the supported
        /// formats. Returns false, with <paramref name="result"/> set to
        /// <see cref="DateTime.MinValue"/>, for null, blank or invalid input.
        /// </summary>
        public static bool TryParse(string value, out DateTime result)
        {
            result = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return DateTime.TryParseExact(
                value.Trim(),
                SupportedFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out result);
        }

        /// <summary>
        /// Returns the parsed date, or <paramref name="defaultValue"/>
        /// when <paramref name="value"/> cannot be parsed.
        /// </summary>
        public static DateTime TryParseOrDefault(string value, DateTime defaultValue)
        {
            return TryParse(value, out DateTime result) ? result : defaultValue;
        }
    }
}
