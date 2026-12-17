export type TradeSide = "Buy" | "Sell";
export type TradeStatus = "Open" | "Closed";

export type Trade = {
  id: string;
  symbol: string;
  side: TradeSide;
  quantity: number;
  price: number;
  status: TradeStatus;
  createdAt: string;
};

export type CreateTradeRequest = Pick<Trade, "symbol" | "side" | "quantity" | "price">;
