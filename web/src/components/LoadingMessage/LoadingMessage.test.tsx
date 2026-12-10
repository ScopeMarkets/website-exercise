import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { LoadingMessage } from "./LoadingMessage";

describe("LoadingMessage", () => {
  it("announces the message as a status", () => {
    render(<LoadingMessage message="Loading trades…" />);

    expect(screen.getByRole("status").textContent).toBe("Loading trades…");
  });
});
