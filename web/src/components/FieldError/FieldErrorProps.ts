/** Props of {@link FieldError}. */
export type FieldErrorProps = {
  /** Element id, for the field's `aria-describedby`. */
  id: string;
  /** Error text; renders nothing when undefined. */
  message: string | undefined;
};
