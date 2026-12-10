import { describe, expect, it } from "vitest";
import { createQueryClient } from "./createQueryClient";

describe("createQueryClient", () => {
  it("does not refetch when the window regains focus or the network reconnects", () => {
    const queries = createQueryClient().getDefaultOptions().queries;

    expect(queries?.refetchOnWindowFocus).toBe(false);
    expect(queries?.refetchOnReconnect).toBe(false);
  });
});
