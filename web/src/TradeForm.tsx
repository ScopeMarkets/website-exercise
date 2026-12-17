import { useId, useState, type FormEvent, type ReactNode } from "react";
import { ApiError, createTrade } from "./api";
import type { TradeSide } from "./types";

type FieldErrors = Record<string, string[]>;

const emptyForm = { symbol: "", side: "" as TradeSide | "", quantity: "", price: "" };

export default function TradeForm({ onCreated }: { onCreated: () => void }) {
  const [form, setForm] = useState(emptyForm);
  const [errors, setErrors] = useState<FieldErrors>({});
  const [failure, setFailure] = useState("");
  const [createdSymbol, setCreatedSymbol] = useState("");
  const [sending, setSending] = useState(false);

  async function submit(event: FormEvent) {
    event.preventDefault();
    const found = findErrors(form);
    setErrors(found);
    setFailure("");
    setCreatedSymbol("");
    if (Object.keys(found).length > 0) return;

    setSending(true);
    try {
      const created = await createTrade({
        symbol: form.symbol,
        side: form.side as TradeSide, // findErrors has made sure that one is selected
        quantity: Number(form.quantity),
        price: Number(form.price),
      });
      setForm(emptyForm);
      setCreatedSymbol(created.symbol);
      onCreated();
    } catch (e) {
      const { message, fieldErrors } = e as ApiError;
      setErrors(fieldErrors);
      if (Object.keys(fieldErrors).length === 0) setFailure(message);
    } finally {
      setSending(false);
    }
  }

  return (
    <section className="panel">
      <h2>New trade</h2>
      <form className="row" onSubmit={submit} noValidate>
        <Field label="Symbol" errors={errors.symbol}>
          {(props) => (
            <input
              {...props}
              value={form.symbol}
              onChange={(e) => setForm({ ...form, symbol: e.target.value })}
              placeholder="EURUSD"
              autoComplete="off"
            />
          )}
        </Field>
        <Field label="Side" errors={errors.side}>
          {(props) => (
            <select
              {...props}
              value={form.side}
              onChange={(e) => setForm({ ...form, side: e.target.value as TradeSide })}
            >
              <option value="" disabled hidden>
                Select side
              </option>
              <option>Buy</option>
              <option>Sell</option>
            </select>
          )}
        </Field>
        <Field label="Quantity" errors={errors.quantity}>
          {(props) => (
            <input
              {...props}
              type="number"
              step="any"
              value={form.quantity}
              onChange={(e) => setForm({ ...form, quantity: e.target.value })}
            />
          )}
        </Field>
        <Field label="Price" errors={errors.price}>
          {(props) => (
            <input
              {...props}
              type="number"
              step="any"
              value={form.price}
              onChange={(e) => setForm({ ...form, price: e.target.value })}
            />
          )}
        </Field>
        <button disabled={sending}>
          {sending && <span className="spinner" aria-hidden="true" />}
          {sending ? "Creating…" : "Create trade"}
        </button>
      </form>
      {failure && (
        <p role="alert" className="error">
          {failure}
        </p>
      )}
      {createdSymbol && (
        <p role="status" className="success">
          {createdSymbol} trade created.
        </p>
      )}
    </section>
  );
}

/** Gives quick feedback for the common mistakes. The server checks every rule again. */
function findErrors(form: typeof emptyForm): FieldErrors {
  const errors: FieldErrors = {};
  if (!form.symbol.trim()) errors.symbol = ["Symbol is required."];
  if (!form.side) errors.side = ["Side must be Buy or Sell."];
  if (!(Number(form.quantity) > 0)) errors.quantity = ["Quantity must be greater than 0."];
  if (!(Number(form.price) > 0)) errors.price = ["Price must be greater than 0."];
  return errors;
}

type ControlProps = { id: string; "aria-invalid": boolean; "aria-describedby"?: string };

/** A label, a control and its errors, connected so that screen readers announce them together. */
function Field(props: { label: string; errors?: string[]; children: (control: ControlProps) => ReactNode }) {
  const id = useId();
  const errorId = `${id}-error`;
  const invalid = props.errors !== undefined;
  return (
    <div className="field">
      <label htmlFor={id}>{props.label}</label>
      {props.children({ id, "aria-invalid": invalid, "aria-describedby": invalid ? errorId : undefined })}
      {invalid && (
        <p id={errorId} className="field-error">
          {props.errors!.join(" ")}
        </p>
      )}
    </div>
  );
}
