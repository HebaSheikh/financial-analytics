namespace FinancialAnalytics.Core;

/// <summary>
/// The ratios the platform reports for one month. A null value means the ratio has no
/// meaning for that month (for example a margin on zero revenue), and the UI prints n/a.
/// </summary>
public sealed record FinancialRatios
{
    public required string Period { get; init; }
    public decimal? GrossMargin { get; init; }
    public decimal? OperatingMargin { get; init; }
    public decimal? NetMargin { get; init; }
    public decimal? CurrentRatio { get; init; }
    public decimal? QuickRatio { get; init; }
    public decimal? DebtToEquity { get; init; }
    public decimal? ReturnOnAssets { get; init; }
    public decimal? ReturnOnEquity { get; init; }
    public decimal WorkingCapital { get; init; }
    public decimal NetIncome { get; init; }
    public decimal Revenue { get; init; }
}
