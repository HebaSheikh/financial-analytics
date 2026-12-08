using FinancialAnalytics.Core;

namespace FinancialAnalytics.Data;

/// <summary>Fills an empty database with the invented sample company. Existing data is left alone.</summary>
public static class SeedData
{
    public static int EnsureSeeded(FinancialDbContext db)
    {
        ArgumentNullException.ThrowIfNull(db);

        if (db.Months.Any()) return 0;

        var months = SampleCompany.Months();
        db.Months.AddRange(months);
        db.SaveChanges();
        return months.Count;
    }
}
