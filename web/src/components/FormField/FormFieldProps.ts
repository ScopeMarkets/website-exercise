import type { ReactNode } from "react";
import type { FormFieldControlProps } from "./FormFieldControlProps";

/** Props of {@link FormField}. */
export type FormFieldProps = {
  /** Label text. */
  label: string;
  /** Error to show, if any. */
  error: string | undefined;
  /** Renders the control with the given attributes. */
  children: (control: FormFieldControlProps) => ReactNode;
};
