import { useState, type ReactNode } from "react";
import { closeTrade } from "./api";
import ConfirmDialog from "./ConfirmDialog";
import type { Trade } from "./types";

/** Called after every attempt to close a trade, with the reason if it failed. */
type OnCloseFinished = (error?: string) => void;

export default function TradeList({ trades, onCloseFinished }: { trades: Trade[]; onCloseFinished: OnCloseFinished }) {
  return (
    <Table busy={false}>
      {trades.map((t) => (
        <tr key={t.id}>
          <td>{t.symbol}</td>
          <td>{t.side}</td>
          <td>{t.quantity}</td>
          <td>{t.price}</td>
          <td>
            <span className={t.status === "Closed" ? "badge closed" : "badge"}>{t.status}</span>
          </td>
          <td>{new Date(t.createdAt).toLocaleString()}</td>
          <td className="action">{t.status === "Open" && <CloseButton trade={t} onFinished={onCloseFinished} />}</td>
        </tr>
      ))}
    </Table>
  );
}

function CloseButton({ trade, onFinished }: { trade: Trade; onFinished: OnCloseFinished }) {
  const [asking, setAsking] = useState(false);
  const [closing, setClosing] = useState(false);

  async function close() {
    setClosing(true);
    try {
      await closeTrade(trade.id);
      onFinished(); // stays blocked: the refreshed list has no button for a closed trade
    } catch (e) {
      setClosing(false);
      onFinished((e as Error).message);
    }
  }

  return (
    <>
      <button className="small outlined" disabled={closing} onClick={() => setAsking(true)}>
        {closing && <span className="spinner" aria-hidden="true" />}
        {closing ? "Closing…" : "Close"}
        <span className="visually-hidden"> {trade.symbol} trade</span>
      </button>
      {asking && (
        <ConfirmDialog
          title="Close this trade?"
          confirmLabel="Close trade"
          onAnswer={(confirmed) => {
            setAsking(false);
            if (confirmed) close();
          }}
        >
          <p>
            <strong>{trade.symbol}</strong>: {trade.side} {trade.quantity} at {trade.price}
          </p>
          <p>A closed trade cannot be opened again.</p>
        </ConfirmDialog>
      )}
    </>
  );
}

/** Stands in for the list while it loads. With as many rows as the list had, the page does not jump. */
export function PlaceholderList({ rows }: { rows: number }) {
  // The widths are close to those of real values, so the columns hardly move when the trades arrive.
  const widths = ["8ch", "4ch", "6ch", "6ch", "7ch", "20ch", "8ch"];
  return (
    <>
      <p role="status" className="visually-hidden">
        Loading trades…
      </p>
      <Table busy>
        {Array.from({ length: rows }, (_, row) => (
          <tr key={row}>
            {widths.map((width, column) => (
              <td key={column}>
                <span className="placeholder" style={{ width }} />
              </td>
            ))}
          </tr>
        ))}
      </Table>
    </>
  );
}

function Table({ busy, children }: { busy: boolean; children: ReactNode }) {
  return (
    <div className="table-wrap">
      <table aria-busy={busy}>
        <thead>
          <tr>
            <th>Symbol</th>
            <th>Side</th>
            <th>Quantity</th>
            <th>Price</th>
            <th>Status</th>
            <th>Created</th>
            <th>
              <span className="visually-hidden">Actions</span>
            </th>
          </tr>
        </thead>
        <tbody>{children}</tbody>
      </table>
    </div>
  );
}
