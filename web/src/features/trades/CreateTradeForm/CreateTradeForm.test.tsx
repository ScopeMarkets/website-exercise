import { fireEvent, screen, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import { getListTradesQueryKey } from "../../../api";
import { makeTrade } from "../../../test/makeTrade";
import { renderWithQueryClient } from "../../../test/renderWithQueryClient";
import { CreateTradeForm } from "./CreateTradeForm";

function fill(values: { symbol?: string; side?: string; quantity?: string; price?: string }) {
  if (values.symbol !== undefined) fireEvent.change(screen.getByLabelText("Symbol"), { target: { value: values.symbol } });
  if (values.side !== undefined) fireEvent.change(screen.getByLabelText("Side"), { target: { value: values.side } });
  if (values.quantity !== undefined) fireEvent.change(screen.getByLabelText("Quantity"), { target: { value: values.quantity } });
  if (values.price !== undefined) fireEvent.change(screen.getByLabelText("Price"), { target: { value: values.price } });
}

function submit() {
  fireEvent.click(screen.getByRole("button", { name: "Create" }));
}

function errorOf(label: string) {
  const describedBy = screen.getByLabelText(label).getAttribute("aria-describedby");
  return describedBy === null ? undefined : document.getElementById(describedBy)?.textContent;
}

function problemResponse(status: number, body: object) {
  return new Response(JSON.stringify({ status, ...body }), {
    status,
    headers: { "Content-Type": "application/problem+json" },
  });
}

describe("CreateTradeForm", () => {
  it("shows the validation messages and sends nothing when the form is empty", async () => {
    const fetchMock = vi.fn();
    vi.stubGlobal("fetch", fetchMock);
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={() => {}} />);

    submit();

    await waitFor(() => expect(errorOf("Symbol")).toBe("Symbol is required."));
    expect(errorOf("Quantity")).toBe("Quantity is required.");
    expect(errorOf("Price")).toBe("Price is required.");
    expect(errorOf("Side")).toBeUndefined();
    expect(fetchMock).not.toHaveBeenCalled();
  });

  it("shows a field's message when the field is left, without submitting", async () => {
    vi.stubGlobal("fetch", vi.fn());
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={() => {}} />);

    fireEvent.blur(screen.getByLabelText("Symbol"));

    await waitFor(() => expect(errorOf("Symbol")).toBe("Symbol is required."));
    expect(errorOf("Quantity")).toBeUndefined();
    expect(errorOf("Price")).toBeUndefined();
  });

  it("updates a visited field's message as the value changes", async () => {
    vi.stubGlobal("fetch", vi.fn());
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={() => {}} />);
    const quantity = screen.getByLabelText("Quantity");

    fireEvent.change(quantity, { target: { value: "5" } });
    fireEvent.blur(quantity);
    await waitFor(() => expect(errorOf("Quantity")).toBeUndefined());

    fireEvent.change(quantity, { target: { value: "0" } });
    await waitFor(() => expect(errorOf("Quantity")).toBe("Quantity must be greater than 0."));

    fireEvent.change(quantity, { target: { value: "10" } });
    await waitFor(() => expect(errorOf("Quantity")).toBeUndefined());
  });

  it("rejects quantity and price that are not greater than 0", async () => {
    vi.stubGlobal("fetch", vi.fn());
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={() => {}} />);

    fill({ symbol: "EURUSD", quantity: "0", price: "-1" });
    submit();

    await waitFor(() => expect(errorOf("Quantity")).toBe("Quantity must be greater than 0."));
    expect(errorOf("Price")).toBe("Price must be greater than 0.");
  });

  it("posts the trade, refreshes the trade list and reports success", async () => {
    const fetchMock = vi.fn().mockResolvedValue(Response.json(makeTrade("1", "EURUSD"), { status: 201 }));
    vi.stubGlobal("fetch", fetchMock);
    const onCreated = vi.fn();
    const { queryClient } = renderWithQueryClient(<CreateTradeForm onCreated={onCreated} onCancel={() => {}} />);
    const invalidate = vi.spyOn(queryClient, "invalidateQueries");

    fill({ symbol: "EURUSD", side: "Sell", quantity: "1000", price: "1.0845" });
    submit();

    await waitFor(() => expect(onCreated).toHaveBeenCalledOnce());
    const [url, init] = fetchMock.mock.calls[0] as [string, RequestInit];
    expect(url).toBe("/api/trades");
    expect(init.method).toBe("POST");
    expect(JSON.parse(init.body as string)).toEqual({ symbol: "EURUSD", side: "Sell", quantity: 1000, price: 1.0845 });
    expect(invalidate).toHaveBeenCalledWith({ queryKey: getListTradesQueryKey() });
  });

  it("disables the form while the trade is being created", async () => {
    vi.stubGlobal("fetch", vi.fn().mockReturnValue(new Promise(() => {})));
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={() => {}} />);

    fill({ symbol: "EURUSD", quantity: "1000", price: "1.1" });
    submit();

    const button = await screen.findByRole("button", { name: "Creating…" });
    expect((button as HTMLButtonElement).disabled).toBe(true);
    expect(screen.getByLabelText("Symbol").matches(":disabled")).toBe(true);
  });

  it("shows the server's field errors under their fields", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        problemResponse(400, { detail: "One or more fields are invalid.", errors: { symbol: ["Symbol is taken."] } }),
      ),
    );
    const onCreated = vi.fn();
    renderWithQueryClient(<CreateTradeForm onCreated={onCreated} onCancel={() => {}} />);

    fill({ symbol: "EURUSD", quantity: "1000", price: "1.1" });
    submit();

    await waitFor(() => expect(errorOf("Symbol")).toBe("Symbol is taken."));
    expect(screen.queryByRole("alert")).toBeNull();
    expect(onCreated).not.toHaveBeenCalled();
  });

  it("shows other errors above the buttons", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(problemResponse(500, { title: "Something went wrong." })));
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={() => {}} />);

    fill({ symbol: "EURUSD", quantity: "1000", price: "1.1" });
    submit();

    expect((await screen.findByRole("alert")).textContent).toBe("Something went wrong.");
  });

  it("cancels without sending anything", () => {
    const fetchMock = vi.fn();
    vi.stubGlobal("fetch", fetchMock);
    const onCancel = vi.fn();
    renderWithQueryClient(<CreateTradeForm onCreated={() => {}} onCancel={onCancel} />);

    fireEvent.click(screen.getByRole("button", { name: "Cancel" }));

    expect(onCancel).toHaveBeenCalledOnce();
    expect(fetchMock).not.toHaveBeenCalled();
  });
});
