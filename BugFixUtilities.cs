// Bug-fix utilities — original sample code, no client data.
using System.Globalization;

public static class BugFixUtilities
{
    /// <summary>Null-safe trim; avoids NullReferenceException on optional fields.</summary>
    public static string SafeTrim(string? value) => value?.Trim() ?? string.Empty;

    /// <summary>Parse a date safely instead of crashing on invalid input.</summary>
    public static DateTime? SafeParseDate(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date) ? date : null;

    /// <summary>De-duplicate by key (e.g. after a join or double submit).</summary>
    public static List<T> DistinctByKey<T, TKey>(
        IEnumerable<T> items, Func<T, TKey> keySelector) =>
        items.GroupBy(keySelector).Select(g => g.First()).ToList();

    /// <summary>Retry a transient failure with increasing delay.</summary>
    public static async Task<T> RetryAsync<T>(
        Func<Task<T>> action, int maxAttempts = 3)
    {
        for (var attempt = 1; ; attempt++)
        {
            try { return await action(); }
            catch (Exception) when (attempt < maxAttempts)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(200 * attempt));
            }
        }
    }

    /// <summary>Consistent money rounding (avoid double / banker's surprises).</summary>
    public static decimal RoundMoney(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}
