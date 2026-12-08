using FinancialAnalytics.Core;
using Microsoft.EntityFrameworkCore;

namespace FinancialAnalytics.Data;

/// <summary>
/// The database the API reads from: one table of monthly figures. SQLite is used so the API
/// runs with no server to install; the model itself is provider-agnostic, so switching to
/// SQL Server is a one-line change in Program.cs.
/// </summary>
public sealed class FinancialDbContext(DbContextOptions<FinancialDbContext> options) : DbContext(options)
{
    public DbSet<MonthlyFinancials> Months => Set<MonthlyFinancials>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var month = modelBuilder.Entity<MonthlyFinancials>();
        month.ToTable("Months");
        month.HasKey(m => m.Period);
        month.Property(m => m.Period).HasMaxLength(7);

        // Money is stored as a decimal with two places. Computed properties are get-only,
        // so EF leaves them out of the table and they are recalculated on read.
        foreach (var property in month.Metadata.GetProperties().Where(p => p.ClrType == typeof(decimal)))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }
    }
}
