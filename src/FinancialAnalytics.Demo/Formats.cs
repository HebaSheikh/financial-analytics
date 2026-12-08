using System.Globalization;

namespace FinancialAnalytics.Demo;

/// <summary>One place for how money and ratios are written, so every page agrees.</summary>
public static class Formats
{
    public static string Money(decimal value)
        => value.ToString("N0", CultureInfo.InvariantCulture) + " EGP";

    public static string MoneyExact(decimal value)
        => value.ToString("N2", CultureInfo.InvariantCulture) + " EGP";

    public static string SignedMoney(decimal value)
        => (value >= 0 ? "+" : "-") + Math.Abs(value).ToString("N0", CultureInfo.InvariantCulture) + " EGP";

    public static string Pct(decimal? value)
        => value is null ? "n/a" : (value.Value * 100m).ToString("0.0", CultureInfo.InvariantCulture) + "%";

    public static string SignedPct(decimal? value)
        => value is null ? "n/a" : (value.Value >= 0 ? "+" : "") + (value.Value * 100m).ToString("0.0", CultureInfo.InvariantCulture) + "%";

    public static string Ratio(decimal? value)
        => value is null ? "n/a" : value.Value.ToString("0.00", CultureInfo.InvariantCulture);

    public static string Tone(decimal? value)
        => value is null ? "flat" : value.Value > 0 ? "up" : value.Value < 0 ? "down" : "flat";

    public static string Period(string period)
        => DateTime.TryParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date)
            ? date.ToString("MMMM yyyy", CultureInfo.InvariantCulture)
            : period;
}
