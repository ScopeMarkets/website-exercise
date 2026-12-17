import { describe, expect, it } from "vitest";
import { ApiError, closeTrade, createTrade, getTrades } from "./api";
import { json, networkError, newTrade, startFakeServer } from "./test/fakeServer";

const request = { symbol: "EURUSD", side: "Buy", quantity: 1000, price: 1.05 } as const;

async function errorOf(promise: Promise<unknown>): Promise<ApiError> {
  const error = await promise.then(
    () => expect.fail("The request should have failed."),
    (e: unknown) => e,
  );
  expect(error).toBeInstanceOf(ApiError);
  return error as ApiError;
}

describe("requests", () => {
  it("loads the trades", async () => {
    const trades = [newTrade(), newTrade({ symbol: "BTCUSDT" })];
    startFakeServer(trades);

    expect(await getTrades()).toEqual(trades);
  });

  it("sends a new trade as JSON and returns the created one", async () => {
    const server = startFakeServer();

    const created = await createTrade(request);

    expect(server.sent("POST")).toMatchObject([{ url: "/api/trades", body: request }]);
    expect(created).toEqual(server.trades[0]);
  });

  it("closes a trade and returns it", async () => {
    const trade = newTrade();
    const server = startFakeServer([trade]);

    const closed = await closeTrade(trade.id);

    expect(server.sent("PATCH")).toMatchObject([{ url: `/api/trades/${trade.id}/close` }]);
    expect(closed).toEqual({ ...trade, status: "Closed" });
  });
});

describe("errors", () => {
  it("keeps the messages for each field of a rejected trade", async () => {
    const errors = { symbol: ["Symbol is required."], price: ["Price must be greater than 0."] };
    startFakeServer().once("POST", () => json(400, { title: "Validation failed", status: 400, errors }));

    const error = await errorOf(createTrade(request));

    expect(error.status).toBe(400);
    expect(error.fieldErrors).toEqual(errors);
  });

  it("uses the explanation from the server as the message", async () => {
    startFakeServer().once("PATCH", () =>
      json(409, { title: "Conflict", status: 409, detail: "The trade is already closed." }),
    );

    const error = await errorOf(closeTrade("any"));

    expect(error.status).toBe(409);
    expect(error.message).toBe("The trade is already closed.");
    expect(error.fieldErrors).toEqual({});
  });

  // The Vite proxy answers with an empty 500 when the API is not running.
  it.each([
    ["empty", new Response(null, { status: 500 })],
    ["HTML", new Response("<h1>Bad gateway</h1>", { status: 502, headers: { "Content-Type": "text/html" } })],
    ["without an explanation", json(500, { title: "An error occurred.", status: 500 })],
  ])("has a readable message when the error response is %s", async (_, response) => {
    startFakeServer().once("GET", () => response);

    const error = await errorOf(getTrades());

    expect(error.status).toBe(response.status);
    expect(error.message).toBe("The server could not handle the request. Please try again.");
  });

  it("has a readable message when the server cannot be reached", async () => {
    startFakeServer().once("GET", networkError);

    const error = await errorOf(getTrades());

    expect(error.status).toBeUndefined();
    expect(error.message).toBe("Could not reach the server. Please try again.");
  });

  it("does not turn a cancelled request into an error message", async () => {
    const server = startFakeServer();
    const controller = new AbortController();
    const reason = new DOMException("Aborted", "AbortError");
    server.once("GET", () => Promise.reject(reason));
    controller.abort(reason);

    await expect(getTrades(controller.signal)).rejects.toBe(reason);
    expect(server.requests[0].signal).toBe(controller.signal);
  });
});
