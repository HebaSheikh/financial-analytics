using FinancialAnalytics.Core;

namespace FinancialAnalytics.Tests;

public class CashFlowForecastServiceTests
{
    private readonly CashFlowForecastService _service = new();

    /// <summary>A month whose cash flow is exactly <paramref name="flow"/>, ending with the given cash balance.</summary>
    private static MonthlyFinancials Month(string period, decimal flow, decimal cash) => new()
    {
        Period = period,
        Revenue = 1000m,
        CostOfGoodsSold = 0m,
        OperatingExpenses = 1000m - flow,
        Cash = cash
    };

    [Fact]
    public void A_flat_history_projects_the_same_flow_forward()
    {
        var history = new[]
        {
            Month("2025-01", 100m, 1000m),
            Month("2025-02", 100m, 1100m),
            Month("2025-03", 100m, 1200m)
        };

        var forecast = _service.Forecast(history, 3);

        Assert.All(forecast, point => Assert.Equal(100m, point.NetCashFlow));
        Assert.Equal(1300m, forecast[0].ClosingCash);
        Assert.Equal(1400m, forecast[1].ClosingCash);
        Assert.Equal(1500m, forecast[2].ClosingCash);
    }

    [Fact]
    public void The_forecast_starts_the_month_after_the_last_one_on_record()
    {
        var history = new[]
        {
            Month("2025-10", 100m, 500m),
            Month("2025-11", 100m, 600m)
        };

        var forecast = _service.Forecast(history, 3);

        Assert.Equal(new[] { "2025-12", "2026-01", "2026-02" }, forecast.Select(p => p.Period));
    }

    [Fact]
    public void A_rising_history_projects_a_rising_flow()
    {
        var history = new[]
        {
            Month("2025-01", 100m, 100m),
            Month("2025-02", 110m, 210m),
            Month("2025-03", 120m, 330m),
            Month("2025-04", 130m, 460m)
        };

        var forecast = _service.Forecast(history, 2);

        // The fitted line sits near the average of the window (115) and climbs by the fitted slope.
        Assert.True(forecast[0].NetCashFlow > 115m);
        Assert.True(forecast[1].NetCashFlow > forecast[0].NetCashFlow);
    }

    [Fact]
    public void The_slope_is_capped_so_one_wild_month_cannot_throw_the_line()
    {
        // A single month with a very large flow, then a normal one.
        var history = new[]
        {
            Month("2025-01", 100m, 100m),
            Month("2025-02", 100m, 200m),
            Month("2025-03", 100m, 300m),
            Month("2025-04", 10_000m, 10_300m)
        };

        var forecast = _service.Forecast(history, 6);

        // Baseline is dominated by the 10,000 month, but the slope may not exceed 10% of it.
        var baseline = new[] { 100m, 100m, 100m, 10_000m }.Average();
        var allowedStep = baseline * 0.10m;
        Assert.True(forecast[5].NetCashFlow - forecast[4].NetCashFlow <= allowedStep + 1m);
    }

    [Fact]
    public void Runway_is_null_when_the_business_generates_cash()
    {
        var history = new[] { Month("2025-01", 100m, 1000m), Month("2025-02", 100m, 1100m) };

        Assert.Null(_service.RunwayMonths(_service.Forecast(history, 6)));
    }

    [Fact]
    public void Runway_counts_the_months_of_cash_left_when_burning()
    {
        var history = new[] { Month("2025-01", -100m, 500m), Month("2025-02", -100m, 400m) };

        var runway = _service.RunwayMonths(_service.Forecast(history, 6));

        Assert.Equal(4, runway);
    }

    [Fact]
    public void Forecasting_needs_at_least_one_month()
        => Assert.Throws<ArgumentException>(() => _service.Forecast(Array.Empty<MonthlyFinancials>(), 6));

    [Fact]
    public void The_horizon_must_be_positive()
    {
        var history = new[] { Month("2025-01", 100m, 100m) };

        Assert.Throws<ArgumentOutOfRangeException>(() => _service.Forecast(history, 0));
    }
}
