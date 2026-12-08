using FinancialAnalytics.Core;
using FinancialAnalytics.Data;
using Microsoft.EntityFrameworkCore;

namespace FinancialAnalytics.Tests;

/// <summary>
/// Proves the data layer really persists: a database is created, seeded once, and read back.
/// SQLite is used in a temporary file, so no server is needed to run the tests.
/// </summary>
public class DatabaseTests
{
    private static FinancialDbContext NewContext(string path)
    {
        var options = new DbContextOptionsBuilder<FinancialDbContext>()
            .UseSqlite($"Data Source={path}")
            .Options;
        return new FinancialDbContext(options);
    }

    [Fact]
    public void Seeding_fills_an_empty_database_once()
    {
        var path = Path.Combine(Path.GetTempPath(), $"fa-test-{Guid.NewGuid():N}.db");
        try
        {
            using (var db = NewContext(path))
            {
                db.Database.EnsureCreated();
                Assert.Equal(24, SeedData.EnsureSeeded(db));
                Assert.Equal(0, SeedData.EnsureSeeded(db)); // second call must not duplicate
                Assert.Equal(24, db.Months.Count());
            }

            // A fresh context on the same file sees the same rows: it was really written.
            using (var db = NewContext(path))
            {
                Assert.Equal(24, db.Months.Count());
                var latest = db.Months.OrderBy(m => m.Period).Last();
                Assert.Equal("2025-12", latest.Period);
                Assert.Equal(SampleCompany.Months()[^1].Revenue, latest.Revenue, 2);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }
}
