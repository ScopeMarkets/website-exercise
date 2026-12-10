/** Props of {@link ConfirmDialog}. */
export type ConfirmDialogProps = {
  /** Whether the dialog is shown. */
  open: boolean;
  /** Dialog heading. */
  title: string;
  /** Question to confirm. */
  message: string;
  /** Text of the confirm button. */
  confirmLabel: string;
  /** Text of the confirm button while busy. */
  busyLabel: string;
  /** Whether the action is running; disables the buttons and Escape. */
  busy: boolean;
  /** Error to show, if any. */
  error: string | undefined;
  /** Called when the user confirms. */
  onConfirm: () => void;
  /** Called on Cancel or Escape. */
  onCancel: () => void;
};
