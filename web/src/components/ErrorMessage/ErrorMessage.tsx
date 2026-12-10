import type { ErrorMessageProps } from "./ErrorMessageProps";

/** Error message, announced as an alert. */
export function ErrorMessage({ message }: ErrorMessageProps) {
  return (
    <p role="alert" className="error">
      {message}
    </p>
  );
}
