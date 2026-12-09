using FinancialAnalytics.Core;
using FinancialAnalytics.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite keeps the API runnable with nothing installed. Swap UseSqlite for UseSqlServer
// and the rest of the code is unchanged.
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=financial-analytics.db";

// SQLite is the default so the API runs with nothing installed. Set Database:Provider to
// "SqlServer" (and give a SQL Server connection string) to run the same model on SQL Server;
// that path applies the migrations in Migrations/SqlServer instead of creating the schema.
var useSqlServer = string.Equals(builder.Configuration["Database:Provider"], "SqlServer", StringComparison.OrdinalIgnoreCase)
                   || connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase);

builder.Services.AddDbContext<FinancialDbContext>(options =>
{
    if (useSqlServer)
    {
        options.UseSqlServer(connectionString);
    }
    else
    {
        options.UseSqlite(connectionString);
    }
});

builder.Services.AddSingleton<RatioAnalysisService>();
builder.Services.AddSingleton<CashFlowForecastService>();
builder.Services.AddSingleton<InvestmentReadinessService>();
builder.Services.AddSingleton<DashboardService>();

var app = builder.Build();

// Create the database and fill it with the invented sample company on first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FinancialDbContext>();
    if (useSqlServer)
    {
        db.Database.Migrate();
    }
    else
    {
        db.Database.EnsureCreated();
    }
    SeedData.EnsureSeeded(db);
}

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    service = "FinancialAnalytics.Api",
    monthsInDatabase = (int?)null
}));

app.MapGet("/api/company", () => Results.Ok(new
{
    name = SampleCompany.Name,
    description = SampleCompany.Description,
    dataIsFictional = true
}));

app.MapGet("/api/records", async (FinancialDbContext db) =>
    Results.Ok(await db.Months.OrderBy(m => m.Period).ToListAsync()));

app.MapGet("/api/records/{period}", async (string period, FinancialDbContext db) =>
{
    var month = await db.Months.FindAsync(period);
    return month is null
        ? Results.NotFound(new { error = $"No month '{period}'. Use yyyy-MM." })
        : Results.Ok(month);
});

app.MapGet("/api/ratios", async (FinancialDbContext db, RatioAnalysisService ratios) =>
{
    var months = await db.Months.OrderBy(m => m.Period).ToListAsync();
    return Results.Ok(ratios.ComputeAll(months));
});

app.MapGet("/api/ratios/{period}", async (string period, FinancialDbContext db, RatioAnalysisService ratios) =>
{
    var month = await db.Months.FindAsync(period);
    return month is null
        ? Results.NotFound(new { error = $"No month '{period}'. Use yyyy-MM." })
        : Results.Ok(ratios.Compute(month));
});

app.MapGet("/api/forecast", async (int? months, FinancialDbContext db, CashFlowForecastService forecast) =>
{
    var history = await db.Months.OrderBy(m => m.Period).ToListAsync();
    if (history.Count == 0) return Results.Problem("The database has no months to forecast from.");

    var horizon = Math.Clamp(months ?? 12, 1, 36);
    var points = forecast.Forecast(history, horizon);
    return Results.Ok(new
    {
        horizonMonths = horizon,
        method = "Straight line fitted to the last six months of cash flow (net income plus depreciation), slope capped at 10% of the average flow per month.",
        runwayMonths = forecast.RunwayMonths(points),
        points
    });
});

app.MapGet("/api/readiness", async (FinancialDbContext db, InvestmentReadinessService readiness, CashFlowForecastService forecast) =>
{
    var history = await db.Months.OrderBy(m => m.Period).ToListAsync();
    if (history.Count == 0) return Results.Problem("The database has no months to score.");

    var runway = forecast.RunwayMonths(forecast.Forecast(history, 12));
    return Results.Ok(readiness.Assess(history[^1], history, runway));
});

app.MapGet("/api/dashboard", async (FinancialDbContext db, DashboardService dashboard) =>
{
    var history = await db.Months.OrderBy(m => m.Period).ToListAsync();
    if (history.Count == 0) return Results.Problem("The database has no months to summarise.");
    return Results.Ok(dashboard.Summarise(history));
});

app.Run();
