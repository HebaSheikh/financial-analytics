import { useEffect, useState } from 'react';
import { api, money, percent, ratio, type Company, type Dashboard } from '../api';

export function Overview() {
  const [company, setCompany] = useState<Company | null>(null);
  const [data, setData] = useState<Dashboard | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    Promise.all([api.company(), api.dashboard()])
      .then(([c, d]) => { setCompany(c); setData(d); })
      .catch((e: Error) => setError(e.message));
  }, []);

  if (error) return <p className="pill">{error}</p>;
  if (!data || !company) return <p className="muted">Loading the numbers…</p>;

  const month = data.latest.period;
  const trend = data.history.slice(-12);
  const top = Math.max(...trend.map((m) => m.revenue));

  return (
    <>
      <p className="eyebrow">.NET 8 · C# · React</p>
      <h1>The numbers behind a business, calculated in code you can read.</h1>
      <p className="lede">
        {company.name}: two years of monthly figures, and four questions answered from them — how the business is
        doing right now, where its cash is heading, how healthy its balance sheet is, and whether it would survive
        an investor's first meeting. Every figure on this page comes from the FinancialAnalytics API.
      </p>

      <h2>Latest month — {month}</h2>
      <div className="grid">
        <div className="card">
          <p className="kpi-label">Revenue</p>
          <p className="kpi-value">{money(data.latest.revenue)}</p>
          <p className="kpi-note"><span className={data.revenueChange >= 0 ? 'up' : 'down'}>{(data.revenueChange * 100).toFixed(1)}%</span> on last month</p>
        </div>
        <div className="card">
          <p className="kpi-label">Net income</p>
          <p className="kpi-value">{money(data.latest.netIncome)}</p>
          <p className="kpi-note"><span className={data.netIncomeChange >= 0 ? 'up' : 'down'}>{(data.netIncomeChange * 100).toFixed(1)}%</span> on last month</p>
        </div>
        <div className="card">
          <p className="kpi-label">Net margin</p>
          <p className="kpi-value">{percent(data.ratios.netMargin)}</p>
          <p className="kpi-note">of every 100 EGP invoiced</p>
        </div>
        <div className="card">
          <p className="kpi-label">Current ratio</p>
          <p className="kpi-value">{ratio(data.ratios.currentRatio)}</p>
          <p className="kpi-note">short-term assets per 1 EGP of short-term bills</p>
        </div>
        <div className="card">
          <p className="kpi-label">Cash</p>
          <p className="kpi-value">{money(data.latest.cash)}</p>
          <p className="kpi-note">{(data.cashChange * 100).toFixed(1)}% on last month</p>
        </div>
      </div>

      <h2 style={{ marginTop: 26 }}>Revenue, last twelve months</h2>
      <div className="card stack">
        {trend.map((m) => (
          <div key={m.period}>
            <div className="row small" style={{ marginBottom: 4 }}>
              <span>{m.period}</span>
              <span className="muted">{money(m.revenue)}</span>
            </div>
            <div className="bar"><span style={{ width: `${Math.round((m.revenue / top) * 100)}%` }} /></div>
          </div>
        ))}
      </div>

      <h2 style={{ marginTop: 26 }}>What it does</h2>
      <div className="grid">
        <div className="card">
          <h2>Ratios, with their formulas</h2>
          <p className="small muted">Margins, liquidity, leverage and returns, each computed in one method you can read in a minute. A ratio with no meaning — a margin on zero revenue — is reported as n/a, never as zero.</p>
        </div>
        <div className="card">
          <h2>A forecast you can argue with</h2>
          <p className="small muted">A straight line fitted to the last six months of cash flow, with the slope capped so one strange month cannot throw it.</p>
        </div>
        <div className="card">
          <h2>A readiness score out of 100</h2>
          <p className="small muted">Five weighted checks: profitability, liquidity, leverage, growth and runway. Every point is shown with the reason it was awarded.</p>
        </div>
      </div>
    </>
  );
}
