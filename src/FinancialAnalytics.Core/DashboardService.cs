namespace FinancialAnalytics.Core;

/// <summary>Builds the overview page: the latest month, its ratios, and the change against the month before.</summary>
public sealed class DashboardService
{
    private readonly RatioAnalysisService _ratios = new();

    public DashboardSummary Summarise(IReadOnlyList<MonthlyFinancials> history)
    {
        ArgumentNullException.ThrowIfNull(history);
        if (history.Count == 0)
            throw new ArgumentException("There is no data to summarise.", nameof(history));

        var latest = history[^1];
        var previous = history.Count > 1 ? history[^2] : null;

        return new DashboardSummary
        {
            Latest = latest,
            Ratios = _ratios.Compute(latest),
            RevenueChange = Change(previous?.Revenue, latest.Revenue),
            NetIncomeChange = Change(previous?.NetIncome, latest.NetIncome),
            CashChange = Change(previous?.Cash, latest.Cash),
            History = history
        };
    }

    private static decimal? Change(decimal? before, decimal now)
        => before is null || before == 0m ? null : (now - before.Value) / before.Value;
}
