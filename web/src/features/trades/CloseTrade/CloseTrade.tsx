import { useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { getListTradesQueryKey, TradeStatus, useCloseTrade } from "../../../api";
import { ConfirmDialog } from "../../../components";
import type { CloseTradeProps } from "./CloseTradeProps";

/**
 * Close button and confirmation for one trade. The dialog stays mounted after the trade closes,
 * so its error stays visible.
 */
export function CloseTrade({ trade }: CloseTradeProps) {
  const [confirming, setConfirming] = useState(false);
  const queryClient = useQueryClient();
  const closeTrade = useCloseTrade({
    mutation: {
      onSuccess: () => setConfirming(false),
      // Also after a failure: the trade may have been closed elsewhere.
      onSettled: () => queryClient.invalidateQueries({ queryKey: getListTradesQueryKey() }),
    },
  });

  function cancel() {
    setConfirming(false);
    closeTrade.reset();
  }

  return (
    <>
      {trade.status === TradeStatus.Open && (
        <button type="button" onClick={() => setConfirming(true)}>
          Close
        </button>
      )}
      <ConfirmDialog
        open={confirming}
        title="Close trade"
        message={`Close the ${trade.side} ${trade.quantity} ${trade.symbol} trade at ${trade.price}?`}
        confirmLabel="Close trade"
        busyLabel="Closing…"
        busy={closeTrade.isPending}
        error={closeTrade.error?.message}
        onConfirm={() => closeTrade.mutate({ id: trade.id })}
        onCancel={cancel}
      />
    </>
  );
}
