import { StrictMode } from "react";
import { act, fireEvent, render, screen, waitFor, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import App from "./App";
import { delayed, json, networkError, newTrade, startFakeServer } from "./test/fakeServer";

// These tests use the page the way a person does and replace only the server,
// so they do not depend on how the page is split into components.

const rowOf = async (symbol: string) => (await screen.findByRole("cell", { name: symbol })).closest("tr")!;
const closeButton = (row: HTMLElement) => within(row).getByRole("button", { name: /close/i });

/** Reports whether the placeholder table was on the page at any moment, however short. */
function watchForPlaceholder() {
  let seen = false;
  const observer = new MutationObserver(() => {
    if (document.querySelector('[aria-busy="true"]')) seen = true;
  });
  observer.observe(document.body, { subtree: true, childList: true, attributes: true });
  return () => seen;
}

describe("trade list", () => {
  it("shows the trades", async () => {
    startFakeServer([newTrade({ symbol: "EURUSD" }), newTrade({ symbol: "BTCUSDT", side: "Sell", status: "Closed" })]);

    render(<App />);

    expect(await rowOf("EURUSD")).toHaveTextContent(/Buy.*Open/);
    expect(await rowOf("BTCUSDT")).toHaveTextContent(/Sell.*Closed/);
  });

  it("shows a placeholder table while the trades are loading", async () => {
    const list = delayed();
    startFakeServer().once("GET", () => list.response);

    render(<App />);

    expect(screen.queryByText("No trades yet.")).not.toBeInTheDocument();
    expect(await screen.findByRole("table")).toHaveAttribute("aria-busy", "true");
    expect(screen.getByText("Loading trades…")).toBeInTheDocument(); // for screen readers
    expect(screen.queryByText("No trades yet.")).not.toBeInTheDocument();

    list.deliver(json(200, [newTrade()]));
    await rowOf("EURUSD");
    expect(screen.getByRole("table")).toHaveAttribute("aria-busy", "false");
    expect(screen.queryByText("Loading trades…")).not.toBeInTheDocument();
  });

  it("does not flash the placeholder table when the server answers quickly", async () => {
    startFakeServer([newTrade()]);
    const placeholderSeen = watchForPlaceholder();

    render(<App />);

    await rowOf("EURUSD");
    expect(placeholderSeen()).toBe(false);
  });

  it("says when there are no trades", async () => {
    startFakeServer([]);

    render(<App />);

    expect(await screen.findByText("No trades yet.")).toBeInTheDocument();
    expect(screen.queryByRole("table")).not.toBeInTheDocument();
  });

  it("explains a failed load in plain words and lets the user try again", async () => {
    startFakeServer([newTrade()]).once("GET", networkError);
    render(<App />);

    const alert = await screen.findByRole("alert");
    expect(alert).toHaveTextContent("Could not reach the server. Please try again.");
    expect(alert).not.toHaveTextContent(/Error:|Failed to fetch/);
    expect(screen.queryByText("No trades yet.")).not.toBeInTheDocument();

    await userEvent.click(screen.getByRole("button", { name: "Try again" }));

    await rowOf("EURUSD");
    expect(screen.queryByRole("alert")).not.toBeInTheDocument();
  });

  // StrictMode runs effects twice in development, so the first request is abandoned.
  it("ignores the failure of an abandoned request", async () => {
    const abandoned = delayed();
    const server = startFakeServer([newTrade()]);
    server.once("GET", () => abandoned.response);

    render(
      <StrictMode>
        <App />
      </StrictMode>,
    );
    await rowOf("EURUSD");
    await act(async () => {
      abandoned.deliver(new Response(null, { status: 500 }));
      await new Promise((resolve) => setTimeout(resolve, 20)); // time for the failure to reach the page
    });

    expect(server.sent("GET")[0].signal?.aborted).toBe(true);
    expect(screen.queryByRole("alert")).not.toBeInTheDocument();
  });
});

describe("create form", () => {
  async function fillIn({ symbol = "GBPUSD", side = "Sell", quantity = "1500.5", price = "1.2734" } = {}) {
    await userEvent.type(screen.getByLabelText("Symbol"), symbol);
    await userEvent.selectOptions(screen.getByLabelText("Side"), side);
    await userEvent.type(screen.getByLabelText("Quantity"), quantity);
    await userEvent.type(screen.getByLabelText("Price"), price);
  }
  const submit = () => userEvent.click(screen.getByRole("button", { name: "Create trade" }));

  it("creates a trade, shows it in the list and clears the form", async () => {
    const server = startFakeServer([newTrade({ symbol: "EURUSD" })]);
    render(<App />);
    await rowOf("EURUSD");
    const placeholderSeen = watchForPlaceholder();

    await fillIn();
    await submit();

    expect(await rowOf("GBPUSD")).toHaveTextContent(/Sell.*Open/);
    expect(placeholderSeen()).toBe(false); // the server answered quickly
    expect(screen.getByText("GBPUSD trade created.")).toBeInTheDocument();
    expect(server.sent("POST").map((r) => r.body)).toEqual([
      { symbol: "GBPUSD", side: "Sell", quantity: 1500.5, price: 1.2734 },
    ]);
    expect(screen.getByLabelText("Symbol")).toHaveValue("");
    expect(screen.getByLabelText("Side")).toHaveDisplayValue("Select side");
    expect(screen.getByLabelText("Quantity")).toHaveDisplayValue("");
    expect(screen.getByLabelText("Price")).toHaveDisplayValue("");
  });

  it("shows the placeholder table when the refresh after a new trade takes long", async () => {
    const refreshed = delayed();
    const server = startFakeServer([newTrade({ symbol: "EURUSD" })]);
    render(<App />);
    await rowOf("EURUSD");
    await fillIn();
    server.once("GET", () => refreshed.response);

    await submit();

    await waitFor(() => expect(screen.getByRole("table")).toHaveAttribute("aria-busy", "true"));
    expect(screen.queryByRole("cell", { name: "EURUSD" })).not.toBeInTheDocument();

    refreshed.deliver(json(200, server.trades));
    await rowOf("GBPUSD");
    expect(screen.getByRole("table")).toHaveAttribute("aria-busy", "false");
  });

  it("points out missing values next to the fields without calling the server", async () => {
    const server = startFakeServer();
    render(<App />);

    await submit();

    expect(screen.getByLabelText("Symbol")).toHaveAccessibleDescription("Symbol is required.");
    expect(screen.getByLabelText("Symbol")).toBeInvalid();
    expect(screen.getByLabelText("Side")).toHaveAccessibleDescription("Side must be Buy or Sell.");
    expect(screen.getByLabelText("Quantity")).toHaveAccessibleDescription("Quantity must be greater than 0.");
    expect(screen.getByLabelText("Price")).toHaveAccessibleDescription("Price must be greater than 0.");
    expect(server.sent("POST")).toHaveLength(0);
  });

  it.each(["0", "-1"])("rejects %s as a quantity and a price", async (value) => {
    const server = startFakeServer();
    render(<App />);

    await fillIn({ quantity: value, price: value });
    await submit();

    expect(screen.getByLabelText("Quantity")).toBeInvalid();
    expect(screen.getByLabelText("Price")).toBeInvalid();
    expect(server.sent("POST")).toHaveLength(0);
  });

  it("shows the errors from the server next to the fields and keeps the input", async () => {
    const server = startFakeServer();
    render(<App />);
    await fillIn();
    server.once("POST", () =>
      json(400, { title: "Validation failed", status: 400, errors: { symbol: ["This symbol cannot be traded."] } }),
    );

    await submit();

    await waitFor(() =>
      expect(screen.getByLabelText("Symbol")).toHaveAccessibleDescription("This symbol cannot be traded."),
    );
    expect(screen.getByLabelText("Symbol")).toHaveValue("GBPUSD");
    expect(screen.getByLabelText("Price")).toHaveDisplayValue("1.2734");
  });

  it("explains a failed request and keeps the input", async () => {
    const server = startFakeServer();
    render(<App />);
    await fillIn();
    server.once("POST", networkError);

    await submit();

    expect(await screen.findByRole("alert")).toHaveTextContent("Could not reach the server. Please try again.");
    expect(screen.getByLabelText("Symbol")).toHaveValue("GBPUSD");
  });

  it("sends the trade only once when the button is clicked twice", async () => {
    const created = delayed();
    const server = startFakeServer();
    render(<App />);
    await fillIn();
    server.once("POST", () => created.response);

    await submit();
    expect(screen.getByRole("button", { name: /creat/i })).toBeDisabled();
    await userEvent.click(screen.getByRole("button", { name: /creat/i }));
    expect(server.sent("POST")).toHaveLength(1);

    created.deliver(json(201, newTrade({ symbol: "GBPUSD" })));
    await waitFor(() => expect(screen.getByRole("button", { name: "Create trade" })).toBeEnabled());
  });
});

describe("closing a trade", () => {
  const dialog = () => screen.getByRole("dialog", { name: "Close this trade?" });
  const answer = (button: "Close trade" | "Cancel") =>
    userEvent.click(within(dialog()).getByRole("button", { name: button }));
  async function closeTrade(symbol: string) {
    await userEvent.click(closeButton(await rowOf(symbol)));
    await answer("Close trade");
  }

  it("is offered only for open trades", async () => {
    startFakeServer([newTrade({ symbol: "EURUSD" }), newTrade({ symbol: "BTCUSDT", status: "Closed" })]);

    render(<App />);

    expect(closeButton(await rowOf("EURUSD"))).toBeInTheDocument();
    expect(within(await rowOf("BTCUSDT")).queryByRole("button")).not.toBeInTheDocument();
  });

  it("closes the chosen trade after a confirmation", async () => {
    const [trade, other] = [newTrade({ symbol: "EURUSD" }), newTrade({ symbol: "BTCUSDT" })];
    const server = startFakeServer([trade, other]);
    render(<App />);

    await userEvent.click(closeButton(await rowOf("EURUSD")));
    expect(dialog()).toHaveTextContent("EURUSD");
    expect(server.sent("PATCH")).toHaveLength(0); // not before the answer
    await answer("Close trade");

    await waitFor(async () => expect(await rowOf("EURUSD")).toHaveTextContent("Closed"));
    expect(screen.queryByRole("dialog")).not.toBeInTheDocument();
    expect(await rowOf("BTCUSDT")).toHaveTextContent("Open");
    expect(server.sent("PATCH").map((r) => r.url)).toEqual([`/api/trades/${trade.id}/close`]);
  });

  it("does nothing when the user cancels", async () => {
    const server = startFakeServer([newTrade()]);
    render(<App />);

    await userEvent.click(closeButton(await rowOf("EURUSD")));
    await answer("Cancel");

    expect(screen.queryByRole("dialog")).not.toBeInTheDocument();
    expect(await rowOf("EURUSD")).toHaveTextContent("Open");
    expect(server.sent("PATCH")).toHaveLength(0);
  });

  it("blocks only the button of the trade that is being closed, until it fails", async () => {
    const closed = delayed();
    const server = startFakeServer([newTrade({ symbol: "EURUSD" }), newTrade({ symbol: "BTCUSDT" })]);
    render(<App />);
    const row = await rowOf("EURUSD");
    server.once("PATCH", () => closed.response);

    await closeTrade("EURUSD");

    expect(within(row).getByRole("button")).toBeDisabled();
    expect(closeButton(await rowOf("BTCUSDT"))).toBeEnabled();
    closed.deliver(new Response(null, { status: 500 }));
    expect(await screen.findByRole("alert")).toHaveTextContent("The server could not handle the request.");
    expect(closeButton(await rowOf("EURUSD"))).toBeEnabled();
  });

  it("explains that someone else closed the trade and refreshes the list", async () => {
    const server = startFakeServer([newTrade()]);
    render(<App />);
    await rowOf("EURUSD");
    server.trades[0] = { ...server.trades[0], status: "Closed" };
    server.once("PATCH", () =>
      json(409, { title: "Conflict", status: 409, detail: "The trade is already closed." }),
    );

    await closeTrade("EURUSD");

    expect(await screen.findByRole("alert")).toHaveTextContent("The trade is already closed.");
    await waitFor(async () => expect(await rowOf("EURUSD")).toHaveTextContent("Closed"));
  });

  it("removes the explanation of a failure after the next successful close", async () => {
    const server = startFakeServer([newTrade()]);
    render(<App />);
    await rowOf("EURUSD");
    server.once("PATCH", networkError);
    await closeTrade("EURUSD");
    await screen.findByRole("alert");

    await closeTrade("EURUSD");

    await waitFor(async () => expect(await rowOf("EURUSD")).toHaveTextContent("Closed"));
    expect(screen.queryByRole("alert")).not.toBeInTheDocument();
  });
});

describe("automatic refresh", () => {
  const start = new Date("2026-12-16T12:00:00Z");
  const toggle = () => screen.getByRole("switch", { name: /Auto-refresh/ });
  const passSeconds = (seconds: number) => act(() => vi.advanceTimersByTimeAsync(seconds * 1000));
  const lastUpdated = (secondsAfterStart: number) =>
    `Last updated: ${new Date(start.getTime() + secondsAfterStart * 1000).toLocaleString()}`;

  beforeEach(() => {
    vi.useFakeTimers({ now: start, toFake: ["setTimeout", "clearTimeout", "setInterval", "clearInterval", "Date"] });
  });
  afterEach(() => {
    vi.useRealTimers();
  });

  async function openPage(trades = [newTrade({ symbol: "EURUSD" })]) {
    const server = startFakeServer(trades);
    render(<App />);
    await passSeconds(0);
    return server;
  }

  it("shows changes made by others within five seconds, and when the list was updated", async () => {
    const server = await openPage();
    expect(screen.getByText(lastUpdated(0))).toBeInTheDocument();
    server.trades.unshift(newTrade({ symbol: "BTCUSDT" }));

    await passSeconds(4);
    expect(screen.queryByRole("cell", { name: "BTCUSDT" })).not.toBeInTheDocument();
    await passSeconds(1);

    expect(screen.getByRole("cell", { name: "BTCUSDT" })).toBeInTheDocument();
    expect(screen.getByText(lastUpdated(5))).toBeInTheDocument();
    await passSeconds(5);
    await passSeconds(5);
    expect(server.sent("GET")).toHaveLength(4); // the first load and after 5, 10 and 15 seconds
  });

  it("leaves the list in place while a slow refresh is running", async () => {
    const server = await openPage();
    server.once("GET", () => delayed().response);

    await passSeconds(5); // the refresh starts
    await passSeconds(6); // and is still waiting

    expect(screen.getByRole("cell", { name: "EURUSD" })).toBeInTheDocument();
    expect(screen.getByRole("table")).toHaveAttribute("aria-busy", "false");
    expect(server.sent("GET")).toHaveLength(2); // waits for the answer instead of asking again
  });

  it("can be switched off, and refreshes at once when it is switched on again", async () => {
    const server = await openPage();
    expect(toggle()).toBeChecked();

    fireEvent.click(toggle());
    await passSeconds(30);
    expect(toggle()).not.toBeChecked();
    expect(server.sent("GET")).toHaveLength(1);

    fireEvent.click(toggle());
    await passSeconds(0);
    expect(server.sent("GET")).toHaveLength(2);
    await passSeconds(5);
    expect(server.sent("GET")).toHaveLength(3);
  });

  it("keeps the list when a refresh fails, says so and tries again", async () => {
    const server = await openPage();
    server.once("GET", networkError);

    await passSeconds(5);
    expect(screen.getByRole("cell", { name: "EURUSD" })).toBeInTheDocument();
    expect(screen.getByText(/Refresh failed/)).toBeInTheDocument();
    expect(screen.getByText(lastUpdated(0))).toBeInTheDocument();

    await passSeconds(5);
    expect(screen.queryByText(/Refresh failed/)).not.toBeInTheDocument();
    expect(screen.getByText(lastUpdated(10))).toBeInTheDocument();
  });

  it("recovers by itself when the first load failed", async () => {
    const server = startFakeServer([newTrade({ symbol: "EURUSD" })]);
    server.once("GET", networkError);
    render(<App />);
    await passSeconds(0);
    expect(screen.getByRole("alert")).toBeInTheDocument();

    await passSeconds(5);

    expect(screen.getByRole("cell", { name: "EURUSD" })).toBeInTheDocument();
    expect(screen.queryByRole("alert")).not.toBeInTheDocument();
  });

  it("pauses while the page is in a hidden tab", async () => {
    const server = await openPage();
    const hidden = vi.spyOn(document, "hidden", "get").mockReturnValue(true);

    await passSeconds(30);
    expect(server.sent("GET")).toHaveLength(1);

    hidden.mockReturnValue(false);
    await passSeconds(5);
    expect(server.sent("GET")).toHaveLength(2);
  });
});
