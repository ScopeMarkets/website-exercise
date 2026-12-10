import { useListTrades } from "../../../api";
import { EmptyMessage, ErrorMessage, LoadingMessage } from "../../../components";
import { TradeTable } from "../TradeTable";

/** Trade list with loading, error and empty states. */
export function TradeList() {
  const { data: trades, error, isPending } = useListTrades();
  return (
    <section className="panel" aria-labelledby="trades-heading">
      <h2 id="trades-heading">Trades</h2>
      {isPending ? (
        <LoadingMessage message="Loading trades…" />
      ) : error ? (
        <ErrorMessage message={error.message} />
      ) : trades.length === 0 ? (
        <EmptyMessage message="No trades yet." />
      ) : (
        <TradeTable trades={trades} />
      )}
    </section>
  );
}
