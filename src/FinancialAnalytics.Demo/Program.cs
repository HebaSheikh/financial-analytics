using FinancialAnalytics.Core;
using FinancialAnalytics.Demo;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// There is no server in this demo: the same C# services the API uses are compiled to
// WebAssembly and run in the browser tab, on the invented sample company.
builder.Services.AddSingleton<IReadOnlyList<MonthlyFinancials>>(_ => SampleCompany.Months());
builder.Services.AddSingleton<RatioAnalysisService>();
builder.Services.AddSingleton<CashFlowForecastService>();
builder.Services.AddSingleton<InvestmentReadinessService>();
builder.Services.AddSingleton<DashboardService>();

await builder.Build().RunAsync();
