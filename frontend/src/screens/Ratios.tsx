import { useEffect, useState } from 'react';
import { api, percent, ratio, type RatioRow } from '../api';

export function Ratios() {
  const [rows, setRows] = useState<RatioRow[] | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.ratios().then(setRows).catch((e: Error) => setError(e.message));
  }, []);

  if (error) return <p className="pill">{error}</p>;
  if (!rows) return <p className="muted">Loading the ratios…</p>;

  const latest = rows[rows.length - 1];

  return (
    <>
      <p className="eyebrow">Ratios</p>
      <h1>Every ratio, with the formula behind it.</h1>
      <p className="lede">
        Ratios are calculated from the monthly figures by the API's ratio service. The latest month is shown as
        cards; the full history is below, newest first.
      </p>

      <div className="grid">
        <div className="card"><p className="kpi-label">Gross margin</p><p className="kpi-value">{percent(latest.grossMargin)}</p></div>
        <div className="card"><p className="kpi-label">Operating margin</p><p className="kpi-value">{percent(latest.operatingMargin)}</p></div>
        <div className="card"><p className="kpi-label">Net margin</p><p className="kpi-value">{percent(latest.netMargin)}</p></div>
        <div className="card"><p className="kpi-label">Current ratio</p><p className="kpi-value">{ratio(latest.currentRatio)}</p></div>
        <div className="card"><p className="kpi-label">Quick ratio</p><p className="kpi-value">{ratio(latest.quickRatio)}</p></div>
        <div className="card"><p className="kpi-label">Debt to equity</p><p className="kpi-value">{ratio(latest.debtToEquity)}</p></div>
        <div className="card"><p className="kpi-label">Return on assets</p><p className="kpi-value">{percent(latest.returnOnAssets)}</p></div>
        <div className="card"><p className="kpi-label">Return on equity</p><p className="kpi-value">{percent(latest.returnOnEquity)}</p></div>
      </div>

      <h2 style={{ marginTop: 26 }}>History</h2>
      <div className="card scroll-x">
        <table>
          <thead>
            <tr>
              <th>Month</th><th>Gross</th><th>Operating</th><th>Net</th><th>Current</th>
              <th className="hide-sm">Quick</th><th className="hide-sm">Debt/equity</th><th className="hide-sm">ROE</th>
            </tr>
          </thead>
          <tbody>
            {[...rows].reverse().map((r) => (
              <tr key={r.period}>
                <td>{r.period}</td>
                <td>{percent(r.grossMargin)}</td>
                <td>{percent(r.operatingMargin)}</td>
                <td>{percent(r.netMargin)}</td>
                <td>{ratio(r.currentRatio)}</td>
                <td className="hide-sm">{ratio(r.quickRatio)}</td>
                <td className="hide-sm">{ratio(r.debtToEquity)}</td>
                <td className="hide-sm">{percent(r.returnOnEquity)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
