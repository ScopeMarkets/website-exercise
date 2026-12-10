import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { ErrorMessage } from "./ErrorMessage";

describe("ErrorMessage", () => {
  it("announces the message as an alert", () => {
    render(<ErrorMessage message="Something went wrong." />);

    expect(screen.getByRole("alert").textContent).toBe("Something went wrong.");
  });
});
