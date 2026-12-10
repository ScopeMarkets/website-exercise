import { describe, expect, it, vi } from "vitest";
import { ApiError } from "./ApiError";
import { customFetch } from "./customFetch";

function stubFetch(response: Response) {
  const fetchMock = vi.fn().mockResolvedValue(response);
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

function problem(status: number, body: object) {
  return new Response(JSON.stringify(body), {
    status,
    headers: { "Content-Type": "application/problem+json" },
  });
}

async function catchApiError(promise: Promise<unknown>): Promise<ApiError> {
  const error = await promise.then(
    () => undefined,
    (reason: unknown) => reason,
  );
  expect(error).toBeInstanceOf(ApiError);
  return error as ApiError;
}

describe("customFetch", () => {
  it("returns the parsed JSON body of a successful response", async () => {
    const fetchMock = stubFetch(Response.json([{ id: "1" }]));

    const result = await customFetch<{ id: string }[]>("/api/trades", { method: "GET" });

    expect(result).toEqual([{ id: "1" }]);
    expect(fetchMock).toHaveBeenCalledWith("/api/trades", { method: "GET" });
  });

  it("returns undefined for a response without a body", async () => {
    stubFetch(new Response(null, { status: 204 }));

    await expect(customFetch<void>("/api/trades", {})).resolves.toBeUndefined();
  });

  it("throws an ApiError with field errors for a validation problem", async () => {
    stubFetch(
      problem(400, {
        status: 400,
        title: "One or more validation errors occurred.",
        detail: "One or more fields are invalid.",
        code: "Trade.Invalid",
        errors: { symbol: ["Symbol is required."] },
      }),
    );

    const error = await catchApiError(customFetch("/api/trades", { method: "POST" }));

    expect(error.status).toBe(400);
    expect(error.code).toBe("Trade.Invalid");
    expect(error.message).toBe("One or more fields are invalid.");
    expect(error.fieldErrors).toEqual({ symbol: ["Symbol is required."] });
  });

  it("throws an ApiError with the problem detail and code", async () => {
    stubFetch(
      problem(409, {
        status: 409,
        title: "Conflict",
        detail: "Trade '1' is already closed.",
        code: "Trade.AlreadyClosed",
      }),
    );

    const error = await catchApiError(customFetch("/api/trades/1/close", { method: "PATCH" }));

    expect(error.status).toBe(409);
    expect(error.code).toBe("Trade.AlreadyClosed");
    expect(error.message).toBe("Trade '1' is already closed.");
    expect(error.fieldErrors).toEqual({});
  });

  it("uses the title when a problem has no detail", async () => {
    stubFetch(problem(404, { status: 404, title: "Not Found" }));

    const error = await catchApiError(customFetch("/api/unknown", {}));

    expect(error.message).toBe("Not Found");
    expect(error.code).toBeUndefined();
  });

  it("throws an ApiError with a generic message when the error body is not a problem", async () => {
    stubFetch(new Response("<html>Bad gateway</html>", { status: 502, headers: { "Content-Type": "text/html" } }));

    const error = await catchApiError(customFetch("/api/trades", {}));

    expect(error.status).toBe(502);
    expect(error.message).toBe("Request failed with status 502.");
    expect(error.fieldErrors).toEqual({});
  });
});
