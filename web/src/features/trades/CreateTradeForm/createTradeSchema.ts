import { z } from "zod";
import { TradeSide } from "../../../api";

/** Rules for a new trade, matching the API's validation. */
export const createTradeSchema = z.object({
  symbol: z.string().refine((symbol) => symbol.trim().length > 0, "Symbol is required."),
  side: z.enum([TradeSide.Buy, TradeSide.Sell], { error: "Side must be Buy or Sell." }),
  quantity: z.number({ error: "Quantity is required." }).gt(0, "Quantity must be greater than 0."),
  price: z.number({ error: "Price is required." }).gt(0, "Price must be greater than 0."),
});
