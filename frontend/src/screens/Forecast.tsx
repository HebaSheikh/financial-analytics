import { useEffect, useState } from 'react';
import { api, money, type Forecast } from '../api';

export function ForecastScreen() {
  const [data, setData] = useState<Forecast | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.forecast().then(setData).catch((e: Error) => setError(e.message));
  }, []);

  if (error) return <p className="pill">{error}</p>;
  if (!data) return <p className="muted">Loading the forecast…</p>;

  const top = Math.max(...data.points.map((p) => p.closingCash), 1);

  return (
    <>
      <p className="eyebrow">Forecast</p>
      <h1>Twelve months of cash, from a line you can check.</h1>
      <p className="lede">{data.method}</p>

      <div className="grid" style={{ marginBottom: 18 }}>
        <div className="card">
          <p className="kpi-label">Horizon</p>
          <p className="kpi-value">{data.horizonMonths} months</p>
        </div>
        <div className="card">
          <p className="kpi-label">Closing cash, last month</p>
          <p className="kpi-value">{money(data.points[data.points.length - 1].closingCash)}</p>
        </div>
        <div className="card">
          <p className="kpi-label">Runway</p>
          <p className="kpi-value">{data.runwayMonths === null ? 'No shortfall' : `${data.runwayMonths} months`}</p>
          <p className="kpi-note">{data.runwayMonths === null ? 'cash never runs out in this horizon' : 'until cash runs out'}</p>
        </div>
      </div>

      <div className="card stack">
        {data.points.map((p) => (
          <div key={p.period}>
            <div className="row small" style={{ marginBottom: 4 }}>
              <span>{p.period}</span>
              <span className="muted">{money(p.closingCash)}</span>
            </div>
            <div className="bar"><span style={{ width: `${Math.round((p.closingCash / top) * 100)}%` }} /></div>
          </div>
        ))}
      </div>

      <h2 style={{ marginTop: 26 }}>Month by month</h2>
      <div className="card scroll-x">
        <table>
          <thead><tr><th>Month</th><th>Net cash flow</th><th>Closing cash</th></tr></thead>
          <tbody>
            {data.points.map((p) => (
              <tr key={p.period}>
                <td>{p.period}</td>
                <td className={p.netCashFlow >= 0 ? 'up' : 'down'}>{money(p.netCashFlow)}</td>
                <td>{money(p.closingCash)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
