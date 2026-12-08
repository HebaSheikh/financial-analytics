namespace FinancialAnalytics.Core;

/// <summary>
/// Two years of invented books for an invented company, so the platform has something to
/// calculate. Every figure here is made up for the demo: no real employer, client or person
/// is represented, and the tax rate is a round placeholder rather than a statement of law.
/// </summary>
public static class SampleCompany
{
    public const string Name = "Nile Ledger Trading";
    public const string Description =
        "A fictional wholesale business with two years of monthly figures: growing revenue, " +
        "a summer dip, one long-term loan and no external funding round.";

    private const decimal StartingRevenue = 720_000m;
    private const decimal MonthlyGrowth = 0.022m;
    private const decimal CogsShare = 0.61m;
    private const decimal StartingOpex = 190_000m;
    private const decimal OpexGrowth = 0.009m;
    private const decimal Depreciation = 32_000m;
    private const decimal Interest = 11_500m;
    private const decimal TaxRate = 0.225m;

    // The company keeps about one month of purchases unpaid (trade payables) and holds a
    // 1.1M cash buffer, paying anything above it out as a dividend. Both are ordinary
    // small-business treasury habits, and they keep the balance sheet realistic.
    private const decimal CashBuffer = 1_100_000m;

    public static IReadOnlyList<MonthlyFinancials> Months()
    {
        var months = new List<MonthlyFinancials>(24);
        var cash = 480_000m;
        var longTermDebt = 880_000m;

        for (var index = 0; index < 24; index++)
        {
            var date = new DateTime(2024, 1, 1).AddMonths(index);
            var period = date.ToString("yyyy-MM");

            var revenue = StartingRevenue * Pow(1m + MonthlyGrowth, index);

            // A quiet summer and a busy December, so the numbers are not a straight line.
            revenue *= date.Month switch
            {
                7 or 8 => 0.92m,
                12 => 1.12m,
                _ => 1m
            };
            revenue = Round(revenue);

            var cogs = Round(revenue * CogsShare);
            var opex = Round(StartingOpex * Pow(1m + OpexGrowth, index));

            var month = new MonthlyFinancials
            {
                Period = period,
                Revenue = revenue,
                CostOfGoodsSold = cogs,
                OperatingExpenses = opex,
                Depreciation = Depreciation,
                Interest = Interest,
                Cash = 0m,
                AccountsReceivable = Round(revenue * 0.45m),
                Inventory = Round(210_000m + 2_500m * index),
                FixedAssets = 1_450_000m,
                CurrentLiabilities = 0m, // set below: one month of purchases
                LongTermLiabilities = longTermDebt,
                Equity = 0m
            };

            // One month of purchases is still owed to suppliers at month end.
            month.CurrentLiabilities = cogs;

            // Tax is charged on the month's profit, and only when there is profit to tax.
            month.Tax = month.PreTaxProfit > 0m ? Round(month.PreTaxProfit * TaxRate) : 0m;

            cash += month.NetCashFlow;

            // Sweep anything above the buffer out to the owners as a dividend.
            if (cash > CashBuffer)
            {
                cash = CashBuffer;
            }

            month.Cash = Round(cash);

            // Keep the balance sheet honest: equity is whatever is left after the liabilities.
            month.Equity = Round(month.TotalAssets - month.TotalLiabilities);

            months.Add(month);
            longTermDebt -= 15_000m;
        }

        return months;
    }

    private static decimal Pow(decimal value, int exponent)
    {
        var result = 1m;
        for (var i = 0; i < exponent; i++) result *= value;
        return result;
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
