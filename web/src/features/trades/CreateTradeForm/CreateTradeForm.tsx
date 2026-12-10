import { zodResolver } from "@hookform/resolvers/zod";
import { useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { getListTradesQueryKey, TradeSide, useCreateTrade, type ApiError } from "../../../api";
import { ErrorMessage, FormField } from "../../../components";
import type { CreateTradeFormProps } from "./CreateTradeFormProps";
import type { CreateTradeFormValues } from "./CreateTradeFormValues";
import { createTradeSchema } from "./createTradeSchema";

const fieldNames: readonly (keyof CreateTradeFormValues)[] = ["symbol", "side", "quantity", "price"];

/** Form for a new trade. */
export function CreateTradeForm({ onCreated, onCancel }: CreateTradeFormProps) {
  const queryClient = useQueryClient();
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<CreateTradeFormValues>({
    resolver: zodResolver(createTradeSchema),
    mode: "onTouched",
    defaultValues: { symbol: "", side: TradeSide.Buy },
  });
  const createTrade = useCreateTrade({
    mutation: {
      onSuccess: async () => {
        await queryClient.invalidateQueries({ queryKey: getListTradesQueryKey() });
        onCreated();
      },
      onError: (error) => showFieldErrors(error),
    },
  });

  function showFieldErrors(error: ApiError) {
    for (const name of fieldNames) {
      const message = error.fieldErrors[name]?.[0];
      if (message !== undefined) {
        setError(name, { message });
      }
    }
  }

  const isPending = createTrade.isPending;
  const hasFieldErrors = createTrade.error !== null && Object.keys(createTrade.error.fieldErrors).length > 0;

  return (
    <form noValidate onSubmit={handleSubmit((values) => createTrade.mutate({ data: values }))}>
      <fieldset className="form-grid" disabled={isPending}>
        <FormField label="Symbol" error={errors.symbol?.message}>
          {(control) => <input {...control} {...register("symbol")} autoComplete="off" />}
        </FormField>
        <FormField label="Side" error={errors.side?.message}>
          {(control) => (
            <select {...control} {...register("side")}>
              <option value={TradeSide.Buy}>Buy</option>
              <option value={TradeSide.Sell}>Sell</option>
            </select>
          )}
        </FormField>
        <FormField label="Quantity" error={errors.quantity?.message}>
          {(control) => <input {...control} {...register("quantity", { valueAsNumber: true })} type="number" step="any" />}
        </FormField>
        <FormField label="Price" error={errors.price?.message}>
          {(control) => <input {...control} {...register("price", { valueAsNumber: true })} type="number" step="any" />}
        </FormField>
      </fieldset>
      {createTrade.error !== null && !hasFieldErrors && <ErrorMessage message={createTrade.error.message} />}
      <div className="form-actions">
        <button type="button" className="secondary" onClick={onCancel} disabled={isPending}>
          Cancel
        </button>
        <button type="submit" disabled={isPending}>
          {isPending ? "Creating…" : "Create"}
        </button>
      </div>
    </form>
  );
}
