/** Error response from the API, with details from its problem details body. */
export class ApiError extends Error {
  /** HTTP status code. */
  readonly status: number;
  /** Error code from the problem's `code` extension, e.g. `Trade.AlreadyClosed`. */
  readonly code: string | undefined;
  /** Messages per invalid field, keyed by field name. */
  readonly fieldErrors: Readonly<Record<string, readonly string[]>>;

  /** @param problem Parsed response body; unexpected fields are ignored. */
  constructor(status: number, problem: unknown) {
    const details = readProblem(problem);
    super(details.detail ?? details.title ?? `Request failed with status ${status}.`);
    this.name = "ApiError";
    this.status = status;
    this.code = details.code;
    this.fieldErrors = details.errors ?? {};
  }
}

function readProblem(problem: unknown): {
  title?: string;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
} {
  if (typeof problem !== "object" || problem === null) {
    return {};
  }

  const { title, detail, code, errors } = problem as Record<string, unknown>;
  return {
    title: typeof title === "string" ? title : undefined,
    detail: typeof detail === "string" ? detail : undefined,
    code: typeof code === "string" ? code : undefined,
    errors: isFieldErrors(errors) ? errors : undefined,
  };
}

function isFieldErrors(value: unknown): value is Record<string, string[]> {
  return (
    typeof value === "object" &&
    value !== null &&
    Object.values(value).every(
      (messages) => Array.isArray(messages) && messages.every((message) => typeof message === "string"),
    )
  );
}
