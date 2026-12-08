using FinancialAnalytics.Core;

namespace FinancialAnalytics.Tests;

public class InvestmentReadinessServiceTests
{
    private readonly InvestmentReadinessService _service = new();

    private static MonthlyFinancials Strong() => new()
    {
        Period = "2025-12",
        Revenue = 1000m,
        CostOfGoodsSold = 500m,
        OperatingExpenses = 250m,
        Depreciation = 50m,
        Interest = 0m,
        Tax = 0m,
        Cash = 500m,
        AccountsReceivable = 200m,
        Inventory = 100m,
        FixedAssets = 1200m,
        CurrentLiabilities = 400m,
        LongTermLiabilities = 100m,
        Equity = 1500m
    };

    private static MonthlyFinancials Weak() => new()
    {
        Period = "2025-12",
        Revenue = 1000m,
        CostOfGoodsSold = 900m,
        OperatingExpenses = 300m,
        Depreciation = 50m,
        Interest = 20m,
        Tax = 0m,
        Cash = 50m,
        AccountsReceivable = 100m,
        Inventory = 100m,
        FixedAssets = 500m,
        CurrentLiabilities = 500m,
        LongTermLiabilities = 800m,
        Equity = -550m
    };

    private static MonthlyFinancials YearBefore(decimal revenue) => new()
    {
        Period = "2024-12",
        Revenue = revenue
    };

    [Fact]
    public void A_profitable_liquid_low_debt_growing_business_scores_full_marks()
    {
        var history = new[] { YearBefore(800m), Strong() };

        var assessment = _service.Assess(Strong(), history, runwayMonths: null);

        Assert.Equal(100, assessment.Score);
        Assert.Equal("Investment ready", assessment.Verdict);
    }

    [Fact]
    public void A_loss_making_indebted_business_scores_nothing()
    {
        var history = new[] { YearBefore(1100m), Weak() };

        var assessment = _service.Assess(Weak(), history, runwayMonths: 2);

        Assert.Equal(0, assessment.Score);
        Assert.Equal("Not ready", assessment.Verdict);
    }

    [Fact]
    public void The_score_is_the_sum_of_the_lines_shown()
    {
        var history = new[] { YearBefore(900m), Strong() };

        var assessment = _service.Assess(Strong(), history, runwayMonths: null);

        Assert.Equal(assessment.Score, assessment.Criteria.Sum(c => c.Points));
        Assert.Equal(100, assessment.Criteria.Sum(c => c.MaxPoints));
    }

    [Fact]
    public void Every_line_carries_a_reason()
    {
        var history = new[] { YearBefore(900m), Strong() };

        var assessment = _service.Assess(Strong(), history, runwayMonths: null);

        Assert.All(assessment.Criteria, criterion => Assert.False(string.IsNullOrWhiteSpace(criterion.Note)));
    }

    [Fact]
    public void Negative_equity_is_not_rewarded_as_good_leverage()
    {
        var history = new[] { YearBefore(1100m), Weak() };

        var assessment = _service.Assess(Weak(), history, runwayMonths: 2);

        var leverage = assessment.Criteria.Single(c => c.Name == "Leverage");
        Assert.Equal(0, leverage.Points);
        Assert.Contains("negative", leverage.Note);
    }

    [Fact]
    public void A_burning_business_with_short_runway_loses_the_runway_points()
    {
        var month = Strong();
        month.OperatingExpenses = 1200m; // turns the month into a loss

        var assessment = _service.Assess(month, new[] { YearBefore(800m), month }, runwayMonths: 2);

        var runway = assessment.Criteria.Single(c => c.Name == "Runway");
        Assert.Equal(0, runway.Points);
    }
}
