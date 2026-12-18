import { useEffect, useState } from 'react';
import { api, type Readiness as ReadinessData } from '../api';

export function Readiness() {
  const [data, setData] = useState<ReadinessData | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.readiness().then(setData).catch((e: Error) => setError(e.message));
  }, []);

  if (error) return <p className="pill">{error}</p>;
  if (!data) return <p className="muted">Loading the score…</p>;

  return (
    <>
      <p className="eyebrow">Readiness</p>
      <h1>An investment-readiness score, point by point.</h1>
      <p className="lede">
        Five weighted checks over the latest month, each worth a fixed number of points. The score is the sum, and
        every point is shown with the reason it was awarded or withheld.
      </p>

      <div className="card row" style={{ marginBottom: 18 }}>
        <div>
          <p className="kpi-label">Score</p>
          <p className="kpi-value" style={{ fontSize: '2.6rem' }}>{data.score}<span className="muted small"> / 100</span></p>
        </div>
        <p className="pill good">{data.verdict}</p>
      </div>

      <div className="card stack">
        {data.criteria.map((c) => (
          <div key={c.name}>
            <div className="row small" style={{ marginBottom: 4 }}>
              <strong>{c.name}</strong>
              <span className="muted">{c.points} / {c.maxPoints}</span>
            </div>
            <div className="bar"><span style={{ width: `${Math.round((c.points / c.maxPoints) * 100)}%` }} /></div>
            <p className="small muted" style={{ margin: '6px 0 0' }}>{c.note}</p>
          </div>
        ))}
      </div>
    </>
  );
}
