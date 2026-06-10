using System.Globalization;

namespace ZakatCalculator.Helpers;

/// <summary>
/// A small reusable helper to format money as Bangladeshi Taka (৳).
/// Keeping this in one place means every screen formats money identically.
/// </summary>
public static class CurrencyFormatter
{
    // We format with invariant culture and a fixed pattern so the output is
    // the same on every machine, regardless of the OS regional settings.
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>
    /// Returns a string like "৳ 1,250,000.00".
    /// </summary>
    public static string FormatBdt(decimal amount)
    {
        return "৳ " + amount.ToString("#,##0.00", Invariant);
    }
}