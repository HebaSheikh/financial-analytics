namespace FinancialAnalytics.Core;

/// <summary>One scored line of the investment-readiness check: what was measured, and why it earned its points.</summary>
public sealed record ReadinessCriterion(string Name, int Points, int MaxPoints, string Note);
