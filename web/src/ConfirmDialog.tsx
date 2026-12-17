import { useEffect, useId, useRef, type ReactNode } from "react";
import { createPortal } from "react-dom";

type Props = {
  title: string;
  confirmLabel: string;
  children: ReactNode;
  /** Called once, when the dialog has been closed in any way. */
  onAnswer: (confirmed: boolean) => void;
};

/** A question in a modal window. The browser keeps the focus inside it and lets Esc cancel it. */
export default function ConfirmDialog({ title, confirmLabel, children, onAnswer }: Props) {
  const ref = useRef<HTMLDialogElement>(null);
  const titleId = useId();

  useEffect(() => {
    if (!ref.current!.open) ref.current!.showModal();
  }, []);

  const close = (answer: "confirm" | "cancel") => ref.current!.close(answer);

  return createPortal(
    <dialog
      ref={ref}
      aria-labelledby={titleId}
      onClose={(e) => onAnswer(e.currentTarget.returnValue === "confirm")}
      onClick={(e) => e.target === e.currentTarget && close("cancel")} // a click outside the window
    >
      <div className="dialog-content">
        <h2 id={titleId}>{title}</h2>
        {children}
        <div className="dialog-buttons">
          <button className="outlined" onClick={() => close("cancel")}>
            Cancel
          </button>
          <button onClick={() => close("confirm")}>{confirmLabel}</button>
        </div>
      </div>
    </dialog>,
    document.body,
  );
}
