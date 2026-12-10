import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { Modal } from "./Modal";

describe("Modal", () => {
  it("shows the content in a dialog labelled by the title when open", () => {
    render(
      <Modal open title="New trade" onClose={() => {}}>
        <p>Content</p>
      </Modal>,
    );

    const dialog = screen.getByRole("dialog", { name: "New trade" });
    expect((dialog as HTMLDialogElement).open).toBe(true);
    expect(screen.getByText("Content")).toBeDefined();
  });

  it("closes the dialog when no longer open", () => {
    const { rerender } = render(
      <Modal open title="New trade" onClose={() => {}}>
        <p>Content</p>
      </Modal>,
    );

    rerender(
      <Modal open={false} title="New trade" onClose={() => {}}>
        <p>Content</p>
      </Modal>,
    );

    expect(screen.queryByRole("dialog")).toBeNull();
  });

  it("asks to close on Escape and leaves the dialog open until told", () => {
    const onClose = vi.fn();
    render(
      <Modal open title="New trade" onClose={onClose}>
        <p>Content</p>
      </Modal>,
    );
    const dialog = screen.getByRole("dialog", { name: "New trade" }) as HTMLDialogElement;

    fireEvent(dialog, new Event("cancel", { cancelable: true }));

    expect(onClose).toHaveBeenCalledOnce();
    expect(dialog.open).toBe(true);
  });
});
