import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { FieldError } from "./FieldError";

describe("FieldError", () => {
  it("shows the message with the given id", () => {
    render(<FieldError id="symbol-error" message="Symbol is required." />);

    expect(screen.getByText("Symbol is required.").id).toBe("symbol-error");
  });

  it("renders nothing without a message", () => {
    const { container } = render(<FieldError id="symbol-error" message={undefined} />);

    expect(container.childElementCount).toBe(0);
  });
});
