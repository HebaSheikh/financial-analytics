namespace FinancialAnalytics.Core;

/// <summary>The whole readiness check for one month: the score out of 100, the verdict band, and every line behind it.</summary>
public sealed record ReadinessAssessment
{
    public required string Period { get; init; }
    public required int Score { get; init; }
    public required string Verdict { get; init; }
    public required IReadOnlyList<ReadinessCriterion> Criteria { get; init; }
}
