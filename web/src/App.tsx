import { useState } from "react";
import TradeForm from "./TradeForm";
import TradeList, { PlaceholderList } from "./TradeList";
import { useTrades } from "./useTrades";

export default function App() {
  const { trades, updatedAt, error, refreshFailed, showPlaceholder, autoRefresh, reload, switchAutoRefresh } =
    useTrades();
  const [closeError, setCloseError] = useState("");

  function reloadAfterChange(closeError = "") {
    setCloseError(closeError);
    reload();
  }

  return (
    <main>
      <h1>Trade Management</h1>
      <p>View, create and close trades.</p>
      <TradeForm onCreated={() => reloadAfterChange()} />
      <section className="panel">
        <div className="panel-header">
          <h2>Trades</h2>
          <div className="refresh">
            <label className="switch">
              <input
                type="checkbox"
                role="switch"
                checked={autoRefresh}
                onChange={(e) => switchAutoRefresh(e.target.checked)}
              />
              Auto-refresh
            </label>
            {updatedAt && !error && <span>Last updated: {updatedAt.toLocaleString()}</span>}
          </div>
        </div>
        {refreshFailed && !error && <p className="warning">Refresh failed. The list may be out of date.</p>}
        {error && (
          <div role="alert" className="error row">
            <span>{error}</span>
            <button onClick={() => reloadAfterChange()}>Try again</button>
          </div>
        )}
        {closeError && !error && (
          <p role="alert" className="error">
            {closeError}
          </p>
        )}
        {showPlaceholder && <PlaceholderList rows={trades?.length || 5} />}
        {!showPlaceholder && trades?.length === 0 && <p className="empty">No trades yet.</p>}
        {!showPlaceholder && trades && trades.length > 0 && (
          <TradeList trades={trades} onCloseFinished={reloadAfterChange} />
        )}
      </section>
    </main>
  );
}
