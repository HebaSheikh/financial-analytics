using System.Globalization;

namespace FinancialAnalytics.Core;

/// <summary>
/// A deliberately simple, explainable forecast: take the recent months of cash flow, fit a
/// straight line through them, and continue that line. No black box, no hidden seasonality
/// model. The slope is capped so one unusual month cannot throw the whole projection.
/// </summary>
public sealed class CashFlowForecastService
{
    private const int WindowMonths = 6;
    private const decimal MaxSlopeShareOfBaseline = 0.10m;

    public IReadOnlyList<ForecastPoint> Forecast(IReadOnlyList<MonthlyFinancials> history, int months = 12)
    {
        ArgumentNullException.ThrowIfNull(history);
        if (history.Count == 0)
            throw new ArgumentException("At least one month of history is needed to forecast.", nameof(history));
        if (months <= 0)
            throw new ArgumentOutOfRangeException(nameof(months), "The number of months to project must be positive.");

        var window = history.Skip(Math.Max(0, history.Count - WindowMonths)).ToList();
        var flows = window.Select(m => m.NetCashFlow).ToList();

        var baseline = flows.Average();
        var slope = Slope(flows);

        // Keep the trend sane: at most 10% of the average flow per month.
        var cap = Math.Abs(baseline) * MaxSlopeShareOfBaseline;
        if (cap > 0m && Math.Abs(slope) > cap)
            slope = Math.Sign(slope) * cap;

        var cash = window[^1].Cash;
        var lastPeriod = ParsePeriod(window[^1].Period);
        var points = new List<ForecastPoint>(months);

        for (var i = 1; i <= months; i++)
        {
            var flow = Round(baseline + slope * i);
            cash += flow;
            points.Add(new ForecastPoint(lastPeriod.AddMonths(i).ToString("yyyy-MM"), flow, Round(cash)));
        }

        return points;
    }

    /// <summary>
    /// Months of cash left if the projected flow is negative; null when the business is
    /// projected to generate cash rather than burn it.
    /// </summary>
    public int? RunwayMonths(IReadOnlyList<ForecastPoint> forecast)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        if (forecast.Count == 0) return null;

        var averageFlow = forecast.Average(p => p.NetCashFlow);
        if (averageFlow >= 0m) return null;

        var startCash = forecast[0].ClosingCash - forecast[0].NetCashFlow;
        if (startCash <= 0m) return 0;

        return (int)Math.Floor(startCash / -averageFlow);
    }

    private static decimal Slope(IReadOnlyList<decimal> values)
    {
        if (values.Count < 2) return 0m;

        // Least squares against the month index 0..n-1.
        var n = values.Count;
        var meanX = (n - 1) / 2m;
        var meanY = values.Average();

        decimal numerator = 0m, denominator = 0m;
        for (var i = 0; i < n; i++)
        {
            var dx = i - meanX;
            numerator += dx * (values[i] - meanY);
            denominator += dx * dx;
        }

        return denominator == 0m ? 0m : numerator / denominator;
    }

    private static DateTime ParsePeriod(string period)
    {
        if (DateTime.TryParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var parsed))
            return parsed;

        throw new ArgumentException($"Period '{period}' is not in yyyy-MM form.", nameof(period));
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
