namespace FinancialAnalytics.Core;

/// <summary>
/// One month of a company's books: the profit-and-loss lines and the balance-sheet
/// lines that the ratios need. Amounts are in EGP.
/// </summary>
public sealed class MonthlyFinancials
{
    /// <summary>Month in yyyy-MM form, for example 2025-03.</summary>
    public string Period { get; set; } = "";

    public decimal Revenue { get; set; }
    public decimal CostOfGoodsSold { get; set; }
    public decimal OperatingExpenses { get; set; }
    public decimal Depreciation { get; set; }
    public decimal Interest { get; set; }
    public decimal Tax { get; set; }

    public decimal Cash { get; set; }
    public decimal AccountsReceivable { get; set; }
    public decimal Inventory { get; set; }
    public decimal FixedAssets { get; set; }

    public decimal CurrentLiabilities { get; set; }
    public decimal LongTermLiabilities { get; set; }
    public decimal Equity { get; set; }

    public decimal GrossProfit => Revenue - CostOfGoodsSold;
    public decimal OperatingProfit => GrossProfit - OperatingExpenses - Depreciation;
    public decimal PreTaxProfit => OperatingProfit - Interest;
    public decimal NetIncome => PreTaxProfit - Tax;
    public decimal CurrentAssets => Cash + AccountsReceivable + Inventory;
    public decimal TotalAssets => CurrentAssets + FixedAssets;
    public decimal TotalLiabilities => CurrentLiabilities + LongTermLiabilities;
    public decimal WorkingCapital => CurrentAssets - CurrentLiabilities;

    /// <summary>
    /// Cash the month produced, approximated as net income plus depreciation.
    /// It is a simplification, and the forecast page says so.
    /// </summary>
    public decimal NetCashFlow => NetIncome + Depreciation;
}
