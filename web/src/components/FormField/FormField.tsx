import { useId } from "react";
import { FieldError } from "../FieldError";
import type { FormFieldProps } from "./FormFieldProps";

/** Labelled form control with its error message. */
export function FormField({ label, error, children }: FormFieldProps) {
  const errorId = useId();
  return (
    <div className="field">
      <label>
        {label}
        {children({
          "aria-invalid": error !== undefined,
          "aria-describedby": error === undefined ? undefined : errorId,
        })}
      </label>
      <FieldError id={errorId} message={error} />
    </div>
  );
}
