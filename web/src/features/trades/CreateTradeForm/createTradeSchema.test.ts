import { describe, expect, it } from "vitest";
import { z } from "zod";
import { createTradeSchema } from "./createTradeSchema";

const valid = { symbol: "EURUSD", side: "Buy", quantity: 1000, price: 1.1 };

function errorsFor(values: Record<string, unknown>) {
  const result = createTradeSchema.safeParse(values);
  return result.success ? {} : z.flattenError(result.error).fieldErrors;
}

describe("createTradeSchema", () => {
  it("accepts a complete trade", () => {
    expect(createTradeSchema.safeParse(valid).success).toBe(true);
  });

  it("keeps the symbol as entered", () => {
    expect(createTradeSchema.parse({ ...valid, symbol: " eurusd " }).symbol).toBe(" eurusd ");
  });

  it.each(["", "   "])("requires a symbol (%j)", (symbol) => {
    expect(errorsFor({ ...valid, symbol })).toEqual({ symbol: ["Symbol is required."] });
  });

  it("requires Buy or Sell", () => {
    expect(errorsFor({ ...valid, side: "Hold" })).toEqual({ side: ["Side must be Buy or Sell."] });
  });

  it.each([
    ["quantity", "Quantity"],
    ["price", "Price"],
  ])("requires %s", (field, label) => {
    expect(errorsFor({ ...valid, [field]: Number.NaN })).toEqual({ [field]: [`${label} is required.`] });
  });

  it.each([
    ["quantity", "Quantity", 0],
    ["quantity", "Quantity", -1],
    ["price", "Price", 0],
    ["price", "Price", -0.01],
  ])("requires %s greater than 0 (%s, %d)", (field, label, value) => {
    expect(errorsFor({ ...valid, [field]: value })).toEqual({ [field]: [`${label} must be greater than 0.`] });
  });
});
