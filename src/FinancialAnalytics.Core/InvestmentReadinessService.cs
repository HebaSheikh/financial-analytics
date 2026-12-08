namespace FinancialAnalytics.Core;

/// <summary>
/// Scores a company out of 100 on the five things an investor looks at first: profitability,
/// liquidity, leverage, growth and runway. The weights and the thresholds are shown in the
/// demo, so the score can be argued with rather than taken on faith.
/// </summary>
public sealed class InvestmentReadinessService
{
    private readonly RatioAnalysisService _ratios = new();

    public ReadinessAssessment Assess(MonthlyFinancials latest, IReadOnlyList<MonthlyFinancials> history, int? runwayMonths)
    {
        ArgumentNullException.ThrowIfNull(latest);
        ArgumentNullException.ThrowIfNull(history);

        var ratios = _ratios.Compute(latest);
        var criteria = new List<ReadinessCriterion>
        {
            Profitability(ratios),
            Liquidity(ratios),
            Leverage(ratios),
            Growth(latest, history),
            Runway(latest, runwayMonths)
        };

        var score = criteria.Sum(c => c.Points);

        return new ReadinessAssessment
        {
            Period = latest.Period,
            Score = score,
            Verdict = VerdictFor(score),
            Criteria = criteria
        };
    }

    private static ReadinessCriterion Profitability(FinancialRatios ratios)
    {
        var margin = ratios.NetMargin;
        var (points, note) = margin switch
        {
            null => (0, "No revenue this month, so a margin cannot be measured."),
            >= 0.15m => (25, $"Net margin {Pct(margin.Value)}: strongly profitable."),
            >= 0.10m => (20, $"Net margin {Pct(margin.Value)}: comfortably profitable."),
            >= 0.05m => (14, $"Net margin {Pct(margin.Value)}: profitable, but thin."),
            >= 0m => (7, $"Net margin {Pct(margin.Value)}: barely profitable."),
            _ => (0, $"Net margin {Pct(margin.Value)}: loss-making.")
        };
        return new ReadinessCriterion("Profitability", points, 25, note);
    }

    private static ReadinessCriterion Liquidity(FinancialRatios ratios)
    {
        var current = ratios.CurrentRatio;
        var (points, note) = current switch
        {
            null => (0, "No current liabilities, so liquidity cannot be measured."),
            >= 1.5m => (20, $"Current ratio {current.Value:0.00}: comfortable cover for short-term bills."),
            >= 1.2m => (15, $"Current ratio {current.Value:0.00}: adequate cover."),
            >= 1.0m => (9, $"Current ratio {current.Value:0.00}: just covered."),
            _ => (0, $"Current ratio {current.Value:0.00}: short-term bills exceed short-term assets.")
        };
        return new ReadinessCriterion("Liquidity", points, 20, note);
    }

    private static ReadinessCriterion Leverage(FinancialRatios ratios)
    {
        var de = ratios.DebtToEquity;

        // Negative equity is its own problem, not a very good leverage ratio.
        if (de is < 0m)
            return new ReadinessCriterion("Leverage", 0, 20,
                $"Debt to equity {de.Value:0.00}: liabilities exceed the assets, so equity is negative.");

        var (points, note) = de switch
        {
            null => (0, "No equity on the books, so leverage cannot be measured."),
            <= 0.5m => (20, $"Debt to equity {de.Value:0.00}: lightly borrowed."),
            <= 1.0m => (15, $"Debt to equity {de.Value:0.00}: sensibly borrowed."),
            <= 2.0m => (8, $"Debt to equity {de.Value:0.00}: heavily borrowed."),
            _ => (0, $"Debt to equity {de.Value:0.00}: debt dwarfs equity.")
        };
        return new ReadinessCriterion("Leverage", points, 20, note);
    }

    private static ReadinessCriterion Growth(MonthlyFinancials latest, IReadOnlyList<MonthlyFinancials> history)
    {
        // Compare with the same month a year earlier when the history is long enough,
        // otherwise with the first month on record.
        var earlier = history.FirstOrDefault(m => m.Period == YearBefore(latest.Period))
                      ?? history.FirstOrDefault();

        if (earlier is null || earlier.Revenue == 0m)
            return new ReadinessCriterion("Growth", 0, 20, "Not enough history to measure revenue growth.");

        var growth = (latest.Revenue - earlier.Revenue) / earlier.Revenue;
        var (points, note) = growth switch
        {
            >= 0.20m => (20, $"Revenue up {Pct(growth)} on a year earlier: fast growth."),
            >= 0.10m => (15, $"Revenue up {Pct(growth)} on a year earlier: steady growth."),
            >= 0m => (8, $"Revenue up {Pct(growth)} on a year earlier: flat."),
            _ => (0, $"Revenue down {Pct(-growth)} on a year earlier: shrinking.")
        };
        return new ReadinessCriterion("Growth", points, 20, note);
    }

    private static ReadinessCriterion Runway(MonthlyFinancials latest, int? runwayMonths)
    {
        if (latest.NetCashFlow >= 0m && runwayMonths is null)
            return new ReadinessCriterion("Runway", 15, 15, "Projected to generate cash, so there is no burn to cover.");

        var months = runwayMonths ?? 0;
        var (points, note) = months switch
        {
            >= 12 => (15, $"{months} months of cash at the projected burn rate."),
            >= 6 => (10, $"{months} months of cash at the projected burn rate."),
            >= 3 => (5, $"{months} months of cash at the projected burn rate: tight."),
            _ => (0, $"{months} months of cash at the projected burn rate: short.")
        };
        return new ReadinessCriterion("Runway", points, 15, note);
    }

    private static string VerdictFor(int score) => score switch
    {
        >= 75 => "Investment ready",
        >= 55 => "Nearly ready",
        >= 35 => "Needs work",
        _ => "Not ready"
    };

    private static string YearBefore(string period)
        => DateTime.TryParseExact(period + "-01", "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
               System.Globalization.DateTimeStyles.None, out var parsed)
            ? parsed.AddYears(-1).ToString("yyyy-MM")
            : "";

    private static string Pct(decimal value) => $"{value * 100m:0.0}%";
}
