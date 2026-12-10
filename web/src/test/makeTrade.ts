import type { TradeResponse } from "../api";

/** Open buy trade with the given id and symbol. */
export function makeTrade(id: string, symbol: string): TradeResponse {
  return {
    id,
    symbol,
    side: "Buy",
    quantity: 1000,
    price: 1.1,
    status: "Open",
    createdAt: "2026-12-09T12:00:00Z",
  };
}
