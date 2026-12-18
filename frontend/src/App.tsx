import { useEffect, useState } from 'react';
import { live } from './api';
import { Overview } from './screens/Overview';
import { Ratios } from './screens/Ratios';
import { ForecastScreen } from './screens/Forecast';
import { Readiness } from './screens/Readiness';

const tabs = ['Overview', 'Ratios', 'Forecast', 'Readiness'] as const;
type Tab = (typeof tabs)[number];

const slug = (tab: Tab) => (tab === 'Overview' ? '' : tab.toLowerCase());

function fromHash(): Tab {
  const found = tabs.find((t) => slug(t) === location.hash.replace('#/', '').replace('#', ''));
  return found ?? 'Overview';
}

export default function App() {
  const [tab, setTab] = useState<Tab>(fromHash);

  useEffect(() => {
    const onHash = () => setTab(fromHash());
    window.addEventListener('hashchange', onHash);
    return () => window.removeEventListener('hashchange', onHash);
  }, []);

  const go = (next: Tab) => {
    location.hash = `/${slug(next)}`;
    setTab(next);
  };

  return (
    <div className="shell">
      <header className="topbar">
        <a className="brand" href="#/" onClick={() => setTab('Overview')}>
          <span className="brand-mark">FA</span>
          <span className="brand-text">
            <strong>FinancialAnalytics</strong>
            <small>Ratios, forecast and readiness, in C#</small>
          </span>
        </a>
        <nav className="nav">
          {tabs.map((t) => (
            <button key={t} className={t === tab ? 'active' : ''} onClick={() => go(t)}>
              {t}
            </button>
          ))}
        </nav>
      </header>

      <main className="page">
        {tab === 'Overview' && <Overview />}
        {tab === 'Ratios' && <Ratios />}
        {tab === 'Forecast' && <ForecastScreen />}
        {tab === 'Readiness' && <Readiness />}
      </main>

      <footer className="footer">
        <p>
          Portfolio demo. Nile Ledger Trading is an invented company and every figure is fictional sample data.
          {!live && ' This build reads the responses the FinancialAnalytics API returned for it; open it with ?api=http://localhost:5100 to drive a running API.'}
        </p>
        <p>
          <a href="https://github.com/HebaSheikh/financial-analytics" target="_blank" rel="noreferrer">Source on GitHub</a>
          {' · '}
          <a href="https://hebasheikh.github.io/financial-analytics/blazor/" target="_blank" rel="noreferrer">The Blazor version of this dashboard</a>
        </p>
      </footer>
    </div>
  );
}
