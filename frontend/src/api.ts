export interface Company { name: string; description: string; dataIsFictional: boolean }
export interface MonthFigures {
  period: string; revenue: number; costOfGoodsSold: number; operatingExpenses: number; depreciation: number;
  interest: number; tax: number; cash: number; accountsReceivable: number; inventory: number; fixedAssets: number;
  currentLiabilities: number; longTermLiabilities: number; equity: number; grossProfit: number; operatingProfit: number;
  preTaxProfit: number; netIncome: number; currentAssets: number; totalAssets: number; totalLiabilities: number;
}
export interface RatioRow {
  period: string; grossMargin: number; operatingMargin: number; netMargin: number; currentRatio: number;
  quickRatio: number; debtToEquity: number; returnOnAssets: number; returnOnEquity: number; workingCapital: number;
  netIncome: number; revenue: number;
}
export interface Dashboard {
  latest: MonthFigures; ratios: RatioRow; revenueChange: number; netIncomeChange: number; cashChange: number; history: MonthFigures[];
}
export interface ForecastPoint { period: string; netCashFlow: number; closingCash: number }
export interface Forecast { horizonMonths: number; method: string; runwayMonths: number | null; points: ForecastPoint[] }
export interface Criterion { name: string; points: number; maxPoints: number; note: string }
export interface Readiness { period: string; score: number; verdict: string; criteria: Criterion[] }

/**
 * Reads the FinancialAnalytics API. With ?api=http://localhost:5100 in the URL every call goes to
 * the running ASP.NET Core API; otherwise it reads the responses that API returned for the sample
 * company, which is what GitHub Pages serves, since Pages can only host static files.
 */
const query = new URLSearchParams(location.search).get('api');
const base = (query ?? '').replace(/\/$/, '');
export const live = base.length > 0;

async function load<T>(name: string, livePath = name): Promise<T> {
  const url = live ? `${base}/api/${livePath}` : `${import.meta.env.BASE_URL}assets/api/${name}.json`;
  const response = await fetch(url);
  if (!response.ok) throw new Error(`${url} answered ${response.status}`);
  return (await response.json()) as T;
}

export const api = {
  company: () => load<Company>('company'),
  dashboard: () => load<Dashboard>('dashboard'),
  ratios: () => load<RatioRow[]>('ratios'),
  forecast: () => load<Forecast>('forecast'),
  readiness: () => load<Readiness>('readiness'),
};

export const money = (value: number) =>
  new Intl.NumberFormat('en-EG', { maximumFractionDigits: 0 }).format(value) + ' EGP';

export const percent = (value: number) => `${(value * 100).toFixed(1)}%`;
export const ratio = (value: number) => value.toFixed(2);
