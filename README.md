# FinancialAnalytics

**Ratios, a cash-flow forecast and an investment-readiness score, in C#.** Two years of monthly books go in; out come the numbers, each one calculated by a class you can read in a few minutes.

[![Live demo](https://img.shields.io/badge/live_demo-hebasheikh.github.io%2Ffinancial--analytics-0090ff?style=flat-square&logo=githubpages&logoColor=white)](https://hebasheikh.github.io/financial-analytics/) [![CI](https://github.com/HebaSheikh/financial-analytics/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/HebaSheikh/financial-analytics/actions/workflows/ci.yml) [![Deploy demo](https://github.com/HebaSheikh/financial-analytics/actions/workflows/deploy-demo.yml/badge.svg?branch=main)](https://github.com/HebaSheikh/financial-analytics/actions/workflows/deploy-demo.yml)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=flat-square&logo=dotnet&logoColor=white) ![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white) ![License: MIT](https://img.shields.io/badge/license-MIT-0090ff?style=flat-square)

[![The overview page](docs/screenshot-overview.png)](https://hebasheikh.github.io/financial-analytics/)

The demo opens a React client with four screens: overview, ratios, forecast, readiness. Every figure on it was worked out by the FinancialAnalytics C# API; GitHub Pages can only serve static files, so the page reads the responses that API returned for the sample company, and points at a live API when you give it one. The Blazor WebAssembly version of the same four screens is still in the repo and still runs at [/financial-analytics/blazor/](https://hebasheikh.github.io/financial-analytics/blazor/).

## Both halves, in one repo

- **UI — `frontend/`**: React + TypeScript (Vite) client with four screens: overview, ratios, forecast, readiness. It calls the API; open the demo with `?api=http://localhost:5100` and every screen reads a running API instead of the recorded responses. On Pages the same client reads `frontend/public/assets/api/*.json`, the responses the API produced for the sample company, so the site is a working client over real API output rather than a mock-up of one.
- **UI, second version — `src/FinancialAnalytics.Demo`**: Blazor WebAssembly app with the same four screens, running the C# services in the browser. Published at `/financial-analytics/blazor/`.
- **API — `src/FinancialAnalytics.Api`**: Minimal-API endpoints over the same services: `GET /api/company`, `GET /api/records`, `GET /api/records/{period}`, `GET /api/ratios`, `GET /api/ratios/{period}`, `GET /api/forecast`, `GET /api/readiness`, `GET /api/dashboard`, `GET /api/health`.
- **Data — `src/FinancialAnalytics.Data`**: EF Core over SQLite by default, with a SQL Server provider and migration set alongside it (`Migrations/SqlServer`): `MonthlyFinancials`, two years of monthly books for the sample company, plus the seeder.
- **Core — `src/FinancialAnalytics.Core`**: `RatioAnalysisService`, `CashFlowForecastService`, `InvestmentReadinessService` and the models they return.
- **Tests — `tests/FinancialAnalytics.Tests`**: xUnit over the ratios, the forecast and the score.

GitHub Pages can only serve static files, so the demo is the UI half compiled to WebAssembly: the same services, running in the browser. The API is real and runs locally with `dotnet run --project src/FinancialAnalytics.Api`; it is not hosted anywhere.

On a phone the wide tables turn into stacked cards, so nothing has to be scrolled sideways:

<img src="docs/screenshot-phone.png" alt="The ratios page on a phone, each ratio as a card" width="320">

```
monthly books  ->  RatioAnalysisService  ->  ratios
               ->  CashFlowForecastService  ->  12-month cash flow
               ->  InvestmentReadinessService  ->  score out of 100
```

## Size and speed

The demo is a Blazor WebAssembly app, so the browser downloads the .NET runtime before the first
page paints. The published site is about 10 MB on disk, counting the compressed copies GitHub Pages
serves; a first visit transfers about 1.9 MB of Brotli-compressed framework files. Building with
`InvariantGlobalization` keeps it there: every format call is invariant, so the 2.6 MB of ICU
data a default build ships is dead weight and is gone. While the download runs, the page shows
the app mark and a progress bar instead of a blank screen.

### What runs where

- **On Pages**: the React client at `/financial-analytics/` and the Blazor client at `/financial-analytics/blazor/`. Both are static builds. The React one reads recorded API responses; the Blazor one computes in the browser from the same C# services. Neither calls a server, because GitHub Pages cannot host one.
- **On your machine**: `dotnet run --project src/FinancialAnalytics.Api` starts the API on `http://localhost:5100`, and `npm start` in `frontend/` serves the React client against it. That is the same client the demo serves, with `?api=` pointed at the API.

### Running it on SQL Server

SQLite is the default so the API runs with nothing installed. To run the same model on SQL Server, set `Database__Provider=SqlServer` and give it a connection string:

```bash
Database__Provider=SqlServer \
ConnectionStrings__Default='Server=localhost;Database=FinancialAnalytics;User Id=sa;Password=***;TrustServerCertificate=True' \
dotnet run --project src/FinancialAnalytics.Api
```

That path applies `src/FinancialAnalytics.Data/Migrations/SqlServer` on startup; SQLite keeps using `EnsureCreated`.

## What it does

| Part | What it answers |
| --- | --- |
| Ratios | Margins, liquidity, leverage and returns for any month, each with its formula shown next to it |
| Forecast | Where cash is heading over the next 6, 12 or 18 months, and how many months of cash are left if it is burning |
| Readiness | A score out of 100 built from five weighted checks, with the reason for every point |
| API | The same calculations behind HTTP endpoints, reading from a real database |

## Quick start

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/HebaSheikh/financial-analytics.git
cd financial-analytics

dotnet test                                          # 32 tests, one per rule
dotnet run --project src/FinancialAnalytics.Api      # http://localhost:5080
```

```bash
curl -s http://localhost:5080/api/dashboard
curl -s "http://localhost:5080/api/forecast?months=12"
curl -s http://localhost:5080/api/readiness
```

`src/FinancialAnalytics.Api/FinancialAnalytics.Api.http` has the same calls ready to run from an IDE.

To run the browser demo locally:

```bash
dotnet run --project src/FinancialAnalytics.Demo
```

## The ratios, and how each one is worked out

| Ratio | Formula | What it tells you |
| --- | --- | --- |
| Gross margin | (revenue − cost of goods) / revenue | What is left from each sale before running the business |
| Operating margin | (gross profit − operating costs − depreciation) / revenue | Profit from trading, before interest and tax |
| Net margin | net income / revenue | What the owners keep from each sale |
| Current ratio | current assets / current liabilities | Whether this year's bills can be paid with this year's assets |
| Quick ratio | (cash + receivables) / current liabilities | The same question with inventory taken out |
| Debt to equity | total liabilities / equity | How much of the business is funded by borrowing |
| Return on assets | net income / total assets | How hard the assets work |
| Return on equity | net income / equity | What the owners' money earned |

A ratio that cannot be calculated — a margin on zero revenue, leverage with no equity — is
reported as `n/a`, never as a misleading zero.

## The forecast, and what it is not

Take the last six months of cash flow, fit a straight line through them, and continue it. The
slope is capped at 10% of the average month so a single unusual month cannot throw the
projection. Cash flow here is net income plus depreciation: a simple stand-in for operating cash
flow that ignores movements in working capital, capital spending and new borrowing.

That is deliberately modest. It is a forecast you can explain on one slide, not a model that
pretends to know next year.

## How the readiness score is built

| Check | Points | Threshold |
| --- | --- | --- |
| Profitability | 25 | Net margin: 15% or better earns full points, below zero earns none |
| Liquidity | 20 | Current ratio: 1.5 or better is comfortable, below 1.0 scores nothing |
| Leverage | 20 | Debt to equity: 0.5 or lower is lightly borrowed, above 2.0 scores nothing (negative equity scores nothing) |
| Growth | 20 | Revenue against the same month a year earlier: 20% or more earns full points |
| Runway | 15 | Months of cash at the projected burn rate; a business generating cash earns full points |

75 and above is "Investment ready", 55 "Nearly ready", 35 "Needs work", below that "Not ready".

![The readiness page](docs/screenshot-readiness.png)

## Layout

```
src/FinancialAnalytics.Core         the maths: entities, ratios, forecast, readiness, sample company
src/FinancialAnalytics.Data         EF Core context and seeding (SQLite)
src/FinancialAnalytics.Api          minimal ASP.NET Core API over the same engine
src/FinancialAnalytics.Demo         Blazor WebAssembly demo (the live link above)
tests/FinancialAnalytics.Tests      xUnit tests, one per rule
```

`FinancialAnalytics.Core` has no dependencies at all: no database, no framework, no clock. That
is what makes each rule cheap to test, and lets the same code run in the API and in the browser.

The API stores its months in SQLite so it runs with nothing installed. The model is
provider-agnostic: change `UseSqlite` to `UseSqlServer` in `Program.cs` and add the provider
package, and nothing else changes.

## Data in this repository is fictional

Nile Ledger Trading is an invented company. Every revenue figure, cost, balance and cash
balance in `SampleCompany` and in the demo is made up for this project. Nothing here comes from
a real employer, client or person, the tax rate is a round placeholder rather than a statement of
current law, and none of this is financial advice. This repository is a personal portfolio
project, not a product, and no client work or production figures appear anywhere in it.

## Tests

```bash
dotnet test
```

The tests are written as sentences: `A_month_with_no_revenue_has_no_margins_rather_than_zero`,
`The_slope_is_capped_so_one_wild_month_cannot_throw_the_line`,
`Seeding_fills_an_empty_database_once`. The last one really writes a SQLite file, seeds it and
reads it back in a fresh context, so persistence is tested rather than assumed.

## Where this could go next

- A seasonal forecast (Holt-Winters) instead of a straight line, with the current one kept as the baseline.
- Import months from an accounting export (CSV from QuickBooks or similar) instead of code.
- What-if scenarios: change one month and see the score move.
- Authentication and one company per user, so it stops being a single-company demo.
- A PDF board pack: ratios, forecast and score in one page.

## Author

Heba Elsheikh — [github.com/HebaSheikh](https://github.com/HebaSheikh)

MIT licensed.
