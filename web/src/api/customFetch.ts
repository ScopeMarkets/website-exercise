import { ApiError } from "./ApiError";

/** Fetch used by the generated client; throws {@link ApiError} for error responses. */
export async function customFetch<T>(url: string, options: RequestInit): Promise<T> {
  const response = await fetch(url, options);
  const body = await readJson(response);
  if (!response.ok) {
    throw new ApiError(response.status, body);
  }

  return body as T;
}

async function readJson(response: Response): Promise<unknown> {
  const contentType = response.headers.get("Content-Type") ?? "";
  return /[/+]json\b/.test(contentType) ? response.json() : undefined;
}

// Orval reads ErrorType only from the mutator file.
/** Error type of the generated hooks. */
export type ErrorType<_Problem> = ApiError;
