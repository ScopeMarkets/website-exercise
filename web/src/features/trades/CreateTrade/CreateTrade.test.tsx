import { fireEvent, screen, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { makeTrade } from "../../../test/makeTrade";
import { renderWithQueryClient } from "../../../test/renderWithQueryClient";
import { CreateTrade } from "./CreateTrade";

function openDialog() {
  fireEvent.click(screen.getByRole("button", { name: "New trade" }));
  return screen.getByRole("dialog", { name: "New trade" });
}

describe("CreateTrade", () => {
  it("opens the form in a dialog", () => {
    renderWithQueryClient(<CreateTrade />);

    expect(screen.queryByRole("dialog")).toBeNull();
    openDialog();

    expect(screen.getByLabelText("Symbol")).toBeDefined();
  });

  it("closes the dialog on Cancel and on Escape", () => {
    renderWithQueryClient(<CreateTrade />);

    openDialog();
    fireEvent.click(screen.getByRole("button", { name: "Cancel" }));
    expect(screen.queryByRole("dialog")).toBeNull();

    fireEvent(openDialog(), new Event("cancel", { cancelable: true }));
    expect(screen.queryByRole("dialog")).toBeNull();
  });

  it("closes the dialog once the trade is created and starts empty next time", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(Response.json(makeTrade("1", "EURUSD"), { status: 201 })));
    renderWithQueryClient(<CreateTrade />);

    openDialog();
    fireEvent.change(screen.getByLabelText("Symbol"), { target: { value: "EURUSD" } });
    fireEvent.change(screen.getByLabelText("Quantity"), { target: { value: "1000" } });
    fireEvent.change(screen.getByLabelText("Price"), { target: { value: "1.1" } });
    fireEvent.click(screen.getByRole("button", { name: "Create" }));

    await waitFor(() => expect(screen.queryByRole("dialog")).toBeNull());
    openDialog();
    expect((screen.getByLabelText("Symbol") as HTMLInputElement).value).toBe("");
  });
});
