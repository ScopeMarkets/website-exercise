import type { ReactNode } from "react";

/** Props of {@link Modal}. */
export type ModalProps = {
  /** Whether the dialog is shown. */
  open: boolean;
  /** Dialog heading. */
  title: string;
  /** Called on Escape. */
  onClose: () => void;
  /** Dialog content. */
  children: ReactNode;
};
