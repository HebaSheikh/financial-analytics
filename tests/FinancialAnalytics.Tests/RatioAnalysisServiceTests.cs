using FinancialAnalytics.Core;

namespace FinancialAnalytics.Tests;

/// <summary>
/// One month with round numbers, so each expected ratio can be checked by hand:
/// revenue 1,000; cost of goods 600; operating costs 200; depreciation 50; interest 20; tax 30.
/// Cash 300, receivables 200, inventory 100, fixed assets 900, current liabilities 400,
/// long-term liabilities 200, equity 900.
/// </summary>
public class RatioAnalysisServiceTests
{
    private readonly RatioAnalysisService _service = new();

    private static MonthlyFinancials Month() => new()
    {
        Period = "2025-06",
        Revenue = 1000m,
        CostOfGoodsSold = 600m,
        OperatingExpenses = 200m,
        Depreciation = 50m,
        Interest = 20m,
        Tax = 30m,
        Cash = 300m,
        AccountsReceivable = 200m,
        Inventory = 100m,
        FixedAssets = 900m,
        CurrentLiabilities = 400m,
        LongTermLiabilities = 200m,
        Equity = 900m
    };

    [Fact]
    public void Gross_margin_is_gross_profit_over_revenue()
        => Assert.Equal(0.40m, _service.Compute(Month()).GrossMargin);

    [Fact]
    public void Operating_margin_leaves_out_interest_and_tax()
        => Assert.Equal(0.15m, _service.Compute(Month()).OperatingMargin);

    [Fact]
    public void Net_margin_is_what_the_owner_keeps()
        => Assert.Equal(0.10m, _service.Compute(Month()).NetMargin);

    [Fact]
    public void Current_ratio_compares_short_term_assets_with_short_term_bills()
        => Assert.Equal(1.50m, _service.Compute(Month()).CurrentRatio);

    [Fact]
    public void Quick_ratio_takes_inventory_out()
        => Assert.Equal(1.25m, _service.Compute(Month()).QuickRatio);

    [Fact]
    public void Debt_to_equity_compares_borrowing_with_owners_money()
        => Assert.Equal(0.6667m, Math.Round(_service.Compute(Month()).DebtToEquity!.Value, 4));

    [Fact]
    public void Return_on_assets_uses_total_assets()
        => Assert.Equal(0.0667m, Math.Round(_service.Compute(Month()).ReturnOnAssets!.Value, 4));

    [Fact]
    public void Return_on_equity_uses_owners_money()
        => Assert.Equal(0.1111m, Math.Round(_service.Compute(Month()).ReturnOnEquity!.Value, 4));

    [Fact]
    public void Working_capital_is_current_assets_minus_current_liabilities()
        => Assert.Equal(200m, _service.Compute(Month()).WorkingCapital);

    [Fact]
    public void A_month_with_no_revenue_has_no_margins_rather_than_zero()
    {
        var month = Month();
        month.Revenue = 0m;

        var ratios = _service.Compute(month);

        Assert.Null(ratios.GrossMargin);
        Assert.Null(ratios.OperatingMargin);
        Assert.Null(ratios.NetMargin);
    }

    [Fact]
    public void A_month_with_no_current_liabilities_has_no_liquidity_ratio()
    {
        var month = Month();
        month.CurrentLiabilities = 0m;

        var ratios = _service.Compute(month);

        Assert.Null(ratios.CurrentRatio);
        Assert.Null(ratios.QuickRatio);
    }

    [Fact]
    public void A_company_with_no_equity_has_no_leverage_or_return_on_equity()
    {
        var month = Month();
        month.Equity = 0m;

        var ratios = _service.Compute(month);

        Assert.Null(ratios.DebtToEquity);
        Assert.Null(ratios.ReturnOnEquity);
    }

    [Fact]
    public void Compute_all_returns_one_row_per_month()
    {
        var months = new[] { Month(), Month(), Month() };

        Assert.Equal(3, _service.ComputeAll(months).Count);
    }
}
