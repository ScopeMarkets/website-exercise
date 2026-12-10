/** Props of {@link CreateTradeForm}. */
export type CreateTradeFormProps = {
  /** Called once the trade is created and the list refreshed. */
  onCreated: () => void;
  /** Called on Cancel. */
  onCancel: () => void;
};
