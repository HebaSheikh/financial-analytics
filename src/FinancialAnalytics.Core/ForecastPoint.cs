namespace FinancialAnalytics.Core;

/// <summary>One projected month: the cash flow it is expected to produce and the cash balance at its end.</summary>
public sealed record ForecastPoint(string Period, decimal NetCashFlow, decimal ClosingCash);
