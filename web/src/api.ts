import type { CreateTradeRequest, Trade } from "./types";

/** A failed request. The message is written for the user and can be shown as it is. */
export class ApiError extends Error {
  constructor(
    message: string,
    /** Missing when the server could not be reached. */
    readonly status?: number,
    /** Validation messages by field name. */
    readonly fieldErrors: Record<string, string[]> = {},
  ) {
    super(message);
    this.name = "ApiError";
  }
}

export function getTrades(signal?: AbortSignal): Promise<Trade[]> {
  return request("/api/trades", { signal });
}

export function createTrade(trade: CreateTradeRequest): Promise<Trade> {
  return request("/api/trades", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(trade),
  });
}

export function closeTrade(id: string): Promise<Trade> {
  return request(`/api/trades/${id}/close`, { method: "PATCH" });
}

async function request<T>(url: string, init: RequestInit): Promise<T> {
  let response: Response;
  try {
    response = await fetch(url, init);
  } catch (e) {
    if (init.signal?.aborted) throw e; // cancelled on purpose, not a failure to report
    throw new ApiError("Could not reach the server. Please try again.");
  }

  if (!response.ok) throw await toApiError(response);
  return response.json() as Promise<T>;
}

async function toApiError(response: Response): Promise<ApiError> {
  // The body is not always problem details: the Vite proxy answers with an empty 500 when the API is down.
  const problem = (await response.json().catch(() => ({}))) as {
    detail?: string;
    errors?: Record<string, string[]>;
  };
  return new ApiError(
    problem.detail ?? "The server could not handle the request. Please try again.",
    response.status,
    problem.errors,
  );
}
