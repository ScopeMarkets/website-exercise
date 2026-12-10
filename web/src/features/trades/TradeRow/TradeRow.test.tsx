import { screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { makeTrade } from "../../../test/makeTrade";
import { renderWithQueryClient } from "../../../test/renderWithQueryClient";
import { TradeRow } from "./TradeRow";

function renderRow(trade: ReturnType<typeof makeTrade>) {
  renderWithQueryClient(
    <table>
      <tbody>
        <TradeRow trade={trade} />
      </tbody>
    </table>,
  );
}

describe("TradeRow", () => {
  it("offers to close an open trade", () => {
    renderRow(makeTrade("1", "EURUSD"));

    expect(screen.getByRole("button", { name: "Close" })).toBeDefined();
    expect(screen.getByText("Open").className).toBe("badge");
  });

  it("offers no action for a closed trade", () => {
    renderRow({ ...makeTrade("1", "EURUSD"), status: "Closed" });

    expect(screen.queryByRole("button")).toBeNull();
    expect(screen.getByText("Closed").className).toBe("badge closed");
  });
});
