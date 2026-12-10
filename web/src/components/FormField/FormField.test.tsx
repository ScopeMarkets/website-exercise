import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { FormField } from "./FormField";

describe("FormField", () => {
  it("labels the control and leaves it valid without an error", () => {
    render(<FormField label="Symbol" error={undefined}>{(control) => <input {...control} />}</FormField>);

    const input = screen.getByLabelText("Symbol");
    expect(input.getAttribute("aria-invalid")).toBe("false");
    expect(input.getAttribute("aria-describedby")).toBeNull();
  });

  it("marks the control invalid and describes it with the error", () => {
    render(<FormField label="Symbol" error="Symbol is required.">{(control) => <input {...control} />}</FormField>);

    const input = screen.getByLabelText("Symbol");
    expect(input.getAttribute("aria-invalid")).toBe("true");
    const describedBy = input.getAttribute("aria-describedby") ?? "";
    expect(document.getElementById(describedBy)?.textContent).toBe("Symbol is required.");
  });
});
