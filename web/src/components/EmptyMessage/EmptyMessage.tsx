import type { EmptyMessageProps } from "./EmptyMessageProps";

/** Message shown in place of an empty list. */
export function EmptyMessage({ message }: EmptyMessageProps) {
  return (
    <p className="muted">
      {message}
    </p>
  );
}
