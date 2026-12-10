import type { TradeResponse } from "../../../api";

/** Props of {@link TradeTable}. */
export type TradeTableProps = {
  /** Trades in display order. */
  trades: readonly TradeResponse[];
};
