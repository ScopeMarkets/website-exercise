import type { FieldErrorProps } from "./FieldErrorProps";

/** Validation message shown under a form field. */
export function FieldError({ id, message }: FieldErrorProps) {
  if (message === undefined) {
    return null;
  }

  return (
    <span id={id} className="field-error">
      {message}
    </span>
  );
}
