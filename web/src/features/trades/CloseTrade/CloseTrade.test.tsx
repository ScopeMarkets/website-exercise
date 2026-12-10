import { fireEvent, screen, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { getListTradesQueryKey } from "../../../api";
import { makeTrade } from "../../../test/makeTrade";
import { renderWithQueryClient } from "../../../test/renderWithQueryClient";
import { CloseTrade } from "./CloseTrade";

const trade = makeTrade("7", "EURUSD");

function openConfirmation() {
  fireEvent.click(screen.getByRole("button", { name: "Close" }));
  return screen.getByRole("dialog", { name: "Close trade" });
}

function confirm() {
  fireEvent.click(screen.getByRole("button", { name: "Close trade" }));
}

describe("CloseTrade", () => {
  it("asks for confirmation and sends nothing until confirmed", () => {
    const fetchMock = vi.fn();
    vi.stubGlobal("fetch", fetchMock);
    renderWithQueryClient(<CloseTrade trade={trade} />);

    const dialog = openConfirmation();

    expect(dialog.textContent).toContain("Close the Buy 1000 EURUSD trade at 1.1?");
    expect(fetchMock).not.toHaveBeenCalled();
  });

  it("cancelling closes the dialog without sending anything", () => {
    const fetchMock = vi.fn();
    vi.stubGlobal("fetch", fetchMock);
    renderWithQueryClient(<CloseTrade trade={trade} />);

    openConfirmation();
    fireEvent.click(screen.getByRole("button", { name: "Cancel" }));

    expect(screen.queryByRole("dialog")).toBeNull();
    expect(fetchMock).not.toHaveBeenCalled();
  });

  it("closes the trade, refreshes the list and closes the dialog", async () => {
    const fetchMock = vi.fn().mockResolvedValue(Response.json({ ...trade, status: "Closed" }));
    vi.stubGlobal("fetch", fetchMock);
    const { queryClient } = renderWithQueryClient(<CloseTrade trade={trade} />);
    const invalidate = vi.spyOn(queryClient, "invalidateQueries");

    openConfirmation();
    confirm();

    await waitFor(() => expect(screen.queryByRole("dialog")).toBeNull());
    expect(fetchMock).toHaveBeenCalledWith("/api/trades/7/close", expect.objectContaining({ method: "PATCH" }));
    expect(invalidate).toHaveBeenCalledWith({ queryKey: getListTradesQueryKey() });
  });

  it("shows progress while the trade is being closed", async () => {
    vi.stubGlobal("fetch", vi.fn().mockReturnValue(new Promise(() => {})));
    renderWithQueryClient(<CloseTrade trade={trade} />);

    openConfirmation();
    confirm();

    const button = await screen.findByRole("button", { name: "Closing…" });
    expect((button as HTMLButtonElement).disabled).toBe(true);
  });

  it("shows a conflict in the dialog and refreshes the list", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ status: 409, detail: "Trade '7' is already closed." }), {
          status: 409,
          headers: { "Content-Type": "application/problem+json" },
        }),
      ),
    );
    const { queryClient } = renderWithQueryClient(<CloseTrade trade={trade} />);
    const invalidate = vi.spyOn(queryClient, "invalidateQueries");

    openConfirmation();
    confirm();

    expect((await screen.findByRole("alert")).textContent).toBe("Trade '7' is already closed.");
    expect(screen.getByRole("dialog", { name: "Close trade" })).toBeDefined();
    expect(invalidate).toHaveBeenCalledWith({ queryKey: getListTradesQueryKey() });
  });

  it("does not show an earlier error when asked again", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ status: 404, title: "Not Found" }), {
          status: 404,
          headers: { "Content-Type": "application/problem+json" },
        }),
      ),
    );
    renderWithQueryClient(<CloseTrade trade={trade} />);

    openConfirmation();
    confirm();
    await screen.findByRole("alert");
    fireEvent.click(screen.getByRole("button", { name: "Cancel" }));
    openConfirmation();

    expect(screen.queryByRole("alert")).toBeNull();
  });
});
