import type { LoadingMessageProps } from "./LoadingMessageProps";

/** Message shown while data loads, announced as a status. */
export function LoadingMessage({ message }: LoadingMessageProps) {
  return (
    <p role="status" className="muted">
      {message}
    </p>
  );
}
