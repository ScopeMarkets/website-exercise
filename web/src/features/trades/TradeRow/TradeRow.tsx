import { TradeStatus } from "../../../api";
import { CloseTrade } from "../CloseTrade";
import type { TradeRowProps } from "./TradeRowProps";

/** One trade as a table row. */
export function TradeRow({ trade }: TradeRowProps) {
  const isOpen = trade.status === TradeStatus.Open;
  return (
    <tr>
      <td>{trade.symbol}</td>
      <td>{trade.side}</td>
      <td>{trade.quantity}</td>
      <td>{trade.price}</td>
      <td>
        <span className={isOpen ? "badge" : "badge closed"}>{trade.status}</span>
      </td>
      <td>{new Date(trade.createdAt).toLocaleString()}</td>
      <td>
        <CloseTrade trade={trade} />
      </td>
    </tr>
  );
}
