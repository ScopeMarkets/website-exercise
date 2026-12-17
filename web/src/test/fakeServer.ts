import { vi } from "vitest";

export type ServerTrade = {
  id: string;
  symbol: string;
  side: "Buy" | "Sell";
  quantity: number;
  price: number;
  status: "Open" | "Closed";
  createdAt: string;
};

type Handler = (init?: RequestInit) => Response | Promise<Response>;

let nextId = 1;

export function newTrade(overrides: Partial<ServerTrade> = {}): ServerTrade {
  return {
    id: `trade-${nextId++}`,
    symbol: "EURUSD",
    side: "Buy",
    quantity: 1000,
    price: 1.05,
    status: "Open",
    createdAt: "2025-02-01T09:00:00Z",
    ...overrides,
  };
}

export function json(status: number, body: unknown): Response {
  const type = status < 400 ? "application/json" : "application/problem+json";
  return new Response(JSON.stringify(body), { status, headers: { "Content-Type": type } });
}

/** What fetch does when there is no connection. */
export function networkError(): Promise<Response> {
  return Promise.reject(new TypeError("Failed to fetch"));
}

/**
 * Replaces fetch with an API that keeps its trades in memory, like the real one. A test can
 * answer the next request itself with `once`, for example with an error or a delayed response.
 */
export function startFakeServer(initial: ServerTrade[] = []) {
  const trades = [...initial];
  const overrides: { method: string; handler: Handler }[] = [];
  const requests: { method: string; url: string; body: unknown; signal?: AbortSignal | null }[] = [];

  function respond(method: string, url: string, init?: RequestInit): Response {
    if (method === "GET" && url === "/api/trades") return json(200, trades);

    if (method === "POST" && url === "/api/trades") {
      const trade = newTrade(JSON.parse(String(init?.body)) as Partial<ServerTrade>);
      trades.unshift(trade);
      return json(201, trade);
    }

    const closedId = /^\/api\/trades\/([^/]+)\/close$/.exec(url)?.[1];
    const index = trades.findIndex((t) => t.id === closedId);
    if (method === "PATCH" && index >= 0) {
      trades[index] = { ...trades[index], status: "Closed" };
      return json(200, trades[index]);
    }

    return new Response(null, { status: 404 });
  }

  vi.stubGlobal("fetch", async (url: string, init?: RequestInit) => {
    const method = init?.method ?? "GET";
    requests.push({ method, url, body: init?.body ? JSON.parse(String(init.body)) : undefined, signal: init?.signal });
    const override = overrides.findIndex((o) => o.method === method);
    if (override >= 0) return overrides.splice(override, 1)[0].handler(init);
    return respond(method, url, init);
  });

  return {
    trades,
    requests,
    once: (method: "GET" | "POST" | "PATCH", handler: Handler) => overrides.push({ method, handler }),
    sent: (method: string) => requests.filter((r) => r.method === method),
  };
}

/** A response that the test delivers when it is ready, to look at the page while a request is pending. */
export function delayed() {
  let deliver!: (response: Response) => void;
  const response = new Promise<Response>((resolve) => (deliver = resolve));
  return { response, deliver };
}
