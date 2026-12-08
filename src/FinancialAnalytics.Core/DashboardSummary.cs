namespace FinancialAnalytics.Core;

/// <summary>The headline numbers for one month, plus how they moved against the month before.</summary>
public sealed record DashboardSummary
{
    public required MonthlyFinancials Latest { get; init; }
    public required FinancialRatios Ratios { get; init; }
    public decimal? RevenueChange { get; init; }
    public decimal? NetIncomeChange { get; init; }
    public decimal? CashChange { get; init; }
    public required IReadOnlyList<MonthlyFinancials> History { get; init; }
}
