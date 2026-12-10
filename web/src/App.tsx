import { CreateTrade, TradeList } from "./features/trades";

/** Dashboard page. */
export default function App() {
  return (
    <main>
      <header className="page-header">
        <div>
          <h1>Trade Management</h1>
          <p>Build a small, production-minded trading dashboard.</p>
        </div>
        <CreateTrade />
      </header>
      <TradeList />
    </main>
  );
}
