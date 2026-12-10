import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { EmptyMessage } from "./EmptyMessage";

describe("EmptyMessage", () => {
  it("shows the message without announcing it", () => {
    render(<EmptyMessage message="No trades yet." />);

    expect(screen.getByText("No trades yet.")).toBeDefined();
    expect(screen.queryByRole("status")).toBeNull();
    expect(screen.queryByRole("alert")).toBeNull();
  });
});
