import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { ConfirmDialog } from "./ConfirmDialog";

function renderDialog(overrides: Partial<Parameters<typeof ConfirmDialog>[0]> = {}) {
  const props = {
    open: true,
    title: "Close trade",
    message: "Close the EURUSD trade?",
    confirmLabel: "Close trade",
    busyLabel: "Closing…",
    busy: false,
    error: undefined,
    onConfirm: vi.fn(),
    onCancel: vi.fn(),
    ...overrides,
  };
  render(<ConfirmDialog {...props} />);
  return props;
}

describe("ConfirmDialog", () => {
  it("shows the question in a dialog labelled by the title", () => {
    renderDialog();

    const dialog = screen.getByRole("dialog", { name: "Close trade" });
    expect(dialog.textContent).toContain("Close the EURUSD trade?");
  });

  it("confirms and cancels through its buttons", () => {
    const props = renderDialog();

    fireEvent.click(screen.getByRole("button", { name: "Close trade" }));
    fireEvent.click(screen.getByRole("button", { name: "Cancel" }));

    expect(props.onConfirm).toHaveBeenCalledOnce();
    expect(props.onCancel).toHaveBeenCalledOnce();
  });

  it("cancels on Escape", () => {
    const props = renderDialog();

    fireEvent(screen.getByRole("dialog"), new Event("cancel", { cancelable: true }));

    expect(props.onCancel).toHaveBeenCalledOnce();
  });

  it("disables both buttons and shows the busy label while busy", () => {
    renderDialog({ busy: true });

    expect((screen.getByRole("button", { name: "Closing…" }) as HTMLButtonElement).disabled).toBe(true);
    expect((screen.getByRole("button", { name: "Cancel" }) as HTMLButtonElement).disabled).toBe(true);
  });

  it("ignores Escape while busy", () => {
    const props = renderDialog({ busy: true });

    fireEvent(screen.getByRole("dialog"), new Event("cancel", { cancelable: true }));

    expect(props.onCancel).not.toHaveBeenCalled();
  });

  it("shows the error as an alert", () => {
    renderDialog({ error: "Trade '1' is already closed." });

    expect(screen.getByRole("alert").textContent).toBe("Trade '1' is already closed.");
  });
});
