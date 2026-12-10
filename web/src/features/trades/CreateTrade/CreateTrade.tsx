import { useState } from "react";
import { Modal } from "../../../components";
import { CreateTradeForm } from "../CreateTradeForm";

/** "New trade" button and dialog with the create form. */
export function CreateTrade() {
  const [open, setOpen] = useState(false);
  const close = () => setOpen(false);

  return (
    <>
      <button type="button" onClick={() => setOpen(true)}>
        New trade
      </button>
      <Modal open={open} title="New trade" onClose={close}>
        {open && <CreateTradeForm onCreated={close} onCancel={close} />}
      </Modal>
    </>
  );
}
