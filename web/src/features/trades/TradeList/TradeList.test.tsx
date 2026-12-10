import { fireEvent, screen, waitFor, within } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { makeTrade } from "../../../test/makeTrade";
import { renderWithQueryClient } from "../../../test/renderWithQueryClient";
import { TradeList } from "./TradeList";

function tradesPanel() {
  return screen.getByRole("region", { name: "Trades" });
}

describe("TradeList", () => {
  it("loads trades through the relative API URL and lists trades that share a symbol", async () => {
    const fetchMock = vi.fn().mockResolvedValue(Response.json([makeTrade("1", "EURUSD"), makeTrade("2", "EURUSD")]));
    vi.stubGlobal("fetch", fetchMock);
    const consoleError = vi.spyOn(console, "error").mockImplementation(() => {});

    renderWithQueryClient(<TradeList />);

    expect(await screen.findAllByText("EURUSD")).toHaveLength(2);
    expect(fetchMock).toHaveBeenCalledWith("/api/trades", expect.objectContaining({ method: "GET" }));
    expect(consoleError).not.toHaveBeenCalled();
    consoleError.mockRestore();
  });

  it("shows a loading message and no table while the trades load", () => {
    vi.stubGlobal("fetch", vi.fn().mockReturnValue(new Promise(() => {})));

    renderWithQueryClient(<TradeList />);

    expect(within(tradesPanel()).getByRole("status").textContent).toBe("Loading trades…");
    expect(screen.queryByRole("table")).toBeNull();
  });

  it("shows the problem detail in the trades panel and no table when loading fails", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ status: 500, title: "Something went wrong." }), {
          status: 500,
          headers: { "Content-Type": "application/problem+json" },
        }),
      ),
    );

    renderWithQueryClient(<TradeList />);

    expect((await within(tradesPanel()).findByRole("alert")).textContent).toBe("Something went wrong.");
    expect(screen.queryByRole("table")).toBeNull();
    expect(screen.queryByRole("status")).toBeNull();
  });

  it("shows a message and no table when there are no trades", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(Response.json([])));

    renderWithQueryClient(<TradeList />);

    expect(await within(tradesPanel()).findByText("No trades yet.")).toBeDefined();
    expect(screen.queryByRole("table")).toBeNull();
  });

  it("keeps the conflict message visible after the refreshed list shows the trade closed", async () => {
    const open = makeTrade("1", "EURUSD");
    let listCalls = 0;
    vi.stubGlobal(
      "fetch",
      vi.fn((_url: string, init: RequestInit) => {
        if (init.method === "PATCH") {
          return Promise.resolve(
            new Response(JSON.stringify({ status: 409, detail: "Trade is already closed." }), {
              status: 409,
              headers: { "Content-Type": "application/problem+json" },
            }),
          );
        }
        listCalls += 1;
        return Promise.resolve(Response.json([listCalls === 1 ? open : { ...open, status: "Closed" }]));
      }),
    );
    renderWithQueryClient(<TradeList />);

    fireEvent.click(await screen.findByRole("button", { name: "Close" }));
    fireEvent.click(screen.getByRole("button", { name: "Close trade" }));

    await waitFor(() => expect(within(tradesPanel()).getByText("Closed")).toBeDefined());
    expect(screen.getByRole("dialog", { name: "Close trade" })).toBeDefined();
    expect(screen.getByRole("alert").textContent).toBe("Trade is already closed.");
  });
});
