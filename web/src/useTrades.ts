import { useEffect, useState } from "react";
import { getTrades } from "./api";
import type { Trade } from "./types";

/** Most answers arrive sooner, and a placeholder that only blinks is a distraction. */
const PLACEHOLDER_DELAY_MS = 200;
const REFRESH_INTERVAL_MS = 5000;

/** Loads the trades and refreshes them in the background while automatic refresh is on. */
export function useTrades() {
  const [trades, setTrades] = useState<Trade[]>(); // undefined until they are loaded
  const [updatedAt, setUpdatedAt] = useState<Date>();
  const [error, setError] = useState("");
  const [refreshFailed, setRefreshFailed] = useState(false);
  const [showPlaceholder, setShowPlaceholder] = useState(false);
  const [autoRefresh, setAutoRefresh] = useState(true);

  // Every new object starts a load and abandons the one before it.
  const [load, setLoad] = useState({ background: false });
  const [finishedLoad, setFinishedLoad] = useState<typeof load>();

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    const timer = load.background
      ? undefined
      : setTimeout(() => setShowPlaceholder(true), PLACEHOLDER_DELAY_MS);

    function finish() {
      clearTimeout(timer);
      setShowPlaceholder(false);
      setFinishedLoad(load);
    }
    getTrades(signal).then(
      (loaded) => {
        if (signal.aborted) return;
        setTrades(loaded);
        setUpdatedAt(new Date());
        setError("");
        setRefreshFailed(false);
        finish();
      },
      (e: Error) => {
        if (signal.aborted) return;
        if (load.background && trades) {
          setRefreshFailed(true); // the next refresh may work, so the list stays
        } else {
          setTrades(undefined);
          setError(e.message);
        }
        finish();
      },
    );

    return () => {
      controller.abort();
      clearTimeout(timer);
    };
  }, [load]);

  // Counts from the end of the last load, so a slow server never gets a second request on top.
  useEffect(() => {
    if (!autoRefresh || finishedLoad !== load) return;
    const timer = setInterval(() => {
      if (!document.hidden) setLoad({ background: true });
    }, REFRESH_INTERVAL_MS);
    return () => clearInterval(timer);
  }, [autoRefresh, load, finishedLoad]);

  return {
    trades,
    updatedAt,
    error,
    refreshFailed,
    showPlaceholder,
    autoRefresh,
    reload() {
      setError("");
      setLoad({ background: false });
    },
    switchAutoRefresh(on: boolean) {
      setAutoRefresh(on);
      if (on) setLoad({ background: true });
    },
  };
}
