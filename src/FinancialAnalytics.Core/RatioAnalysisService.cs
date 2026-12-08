namespace FinancialAnalytics.Core;

/// <summary>
/// Turns one month of books into the standard ratios, with each formula in one place so it
/// can be read and checked. Every division is guarded: a ratio with no meaning is null, not zero.
/// </summary>
public sealed class RatioAnalysisService
{
    public FinancialRatios Compute(MonthlyFinancials month)
    {
        ArgumentNullException.ThrowIfNull(month);

        return new FinancialRatios
        {
            Period = month.Period,
            // Margins are a share of revenue, so revenue is the denominator.
            GrossMargin = Divide(month.GrossProfit, month.Revenue),
            OperatingMargin = Divide(month.OperatingProfit, month.Revenue),
            NetMargin = Divide(month.NetIncome, month.Revenue),

            // Liquidity compares what is already cash (or close to it) with what is due within a year.
            CurrentRatio = Divide(month.CurrentAssets, month.CurrentLiabilities),
            QuickRatio = Divide(month.Cash + month.AccountsReceivable, month.CurrentLiabilities),

            // Leverage compares borrowed money with the owners' money.
            DebtToEquity = Divide(month.TotalLiabilities, month.Equity),

            // Returns put profit against the assets and the equity that produced it.
            ReturnOnAssets = Divide(month.NetIncome, month.TotalAssets),
            ReturnOnEquity = Divide(month.NetIncome, month.Equity),

            WorkingCapital = month.WorkingCapital,
            NetIncome = month.NetIncome,
            Revenue = month.Revenue
        };
    }

    public IReadOnlyList<FinancialRatios> ComputeAll(IEnumerable<MonthlyFinancials> months)
    {
        ArgumentNullException.ThrowIfNull(months);
        return months.Select(Compute).ToList();
    }

    private static decimal? Divide(decimal numerator, decimal denominator)
        => denominator == 0m ? null : numerator / denominator;
}
