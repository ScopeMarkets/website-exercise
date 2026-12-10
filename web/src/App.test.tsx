import { screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import App from "./App";
import { makeTrade } from "./test/makeTrade";
import { renderWithQueryClient } from "./test/renderWithQueryClient";

describe("App", () => {
  it("shows the page heading and the trade list", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(Response.json([makeTrade("1", "EURUSD")])));

    renderWithQueryClient(<App />);

    expect(screen.getByRole("heading", { level: 1, name: "Trade Management" })).toBeDefined();
    expect(await screen.findByText("EURUSD")).toBeDefined();
  });
});
