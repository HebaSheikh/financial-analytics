using FinancialAnalytics.Core;

namespace FinancialAnalytics.Tests;

public class SampleCompanyTests
{
    [Fact]
    public void The_sample_company_has_two_years_of_months_in_order()
    {
        var months = SampleCompany.Months();

        Assert.Equal(24, months.Count);
        Assert.Equal("2024-01", months[0].Period);
        Assert.Equal("2025-12", months[^1].Period);
        Assert.Equal(24, months.Select(m => m.Period).Distinct().Count());
    }

    [Fact]
    public void Every_month_balances_assets_against_liabilities_and_equity()
    {
        foreach (var month in SampleCompany.Months())
        {
            Assert.Equal(month.TotalAssets, month.TotalLiabilities + month.Equity, 2);
        }
    }

    [Fact]
    public void Every_month_has_revenue_and_positive_cash()
    {
        foreach (var month in SampleCompany.Months())
        {
            Assert.True(month.Revenue > 0m);
            Assert.True(month.Cash > 0m);
        }
    }

    [Fact]
    public void The_sample_company_is_profitable_in_its_final_month()
    {
        var latest = SampleCompany.Months()[^1];

        Assert.True(latest.NetIncome > 0m);
    }
}
