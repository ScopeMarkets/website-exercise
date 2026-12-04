import { useEffect, useState } from "react";
type Trade = {
  id: string;
  symbol: string;
  side: "Buy" | "Sell";
  quantity: number;
  price: number;
  status: "Open" | "Closed";
  createdAt: string;
};
export default function App() {
  const [trades, setTrades] = useState<Trade[]>([]);
  const [error, setError] = useState("");
  useEffect(() => {
    fetch("http://localhost:5050/api/trades")
      .then(async (r) => {
        if (!r.ok) throw new Error("Unable to load trades");
        return r.json();
      })
      .then(setTrades)
      .catch((e) => setError(String(e)));
  }, []);
  return (
    <main>
      <h1>Trade Management</h1>
      <p>Build a small, production-minded trading dashboard.</p>
      {error && (
        <p role="alert" className="error">
          {error}
        </p>
      )}
      <section className="panel">
        <h2>Trades</h2>
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Symbol</th>
                <th>Side</th>
                <th>Quantity</th>
                <th>Price</th>
                <th>Status</th>
                <th>Created</th>
              </tr>
            </thead>
            <tbody>
              {trades.map((t) => (
                <tr key={t.symbol}>
                  <td>{t.symbol}</td>
                  <td>{t.side}</td>
                  <td>{t.quantity}</td>
                  <td>{t.price}</td>
                  <td>{t.status}</td>
                  <td>{new Date(t.createdAt).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
      {/* TODO: Add create-trade form, close action, validation, loading/error states. */}
    </main>
  );
}
