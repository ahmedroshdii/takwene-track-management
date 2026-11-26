import { HttpErrorResponse } from '@angular/common/http';
import { Observable, OperatorFunction, catchError, map, of, startWith } from 'rxjs';
import { ProblemDetails } from './models';

/** UI state for one HTTP request: exactly one of loading / loaded / error at a time. */
export type LoadState<T> =
  | { status: 'loading' }
  | { status: 'loaded'; data: T }
  | { status: 'error'; message: string; httpStatus: number };

/** Wraps a request so the template can switch on its state instead of juggling flags. */
export function toLoadState<T>(): OperatorFunction<T, LoadState<T>> {
  return (source: Observable<T>) =>
    source.pipe(
      map((data): LoadState<T> => ({ status: 'loaded', data })),
      startWith<LoadState<T>>({ status: 'loading' }),
      catchError((error: unknown) =>
        of<LoadState<T>>({
          status: 'error',
          message: errorMessage(error),
          httpStatus: error instanceof HttpErrorResponse ? error.status : 0,
        }),
      ),
    );
}

/** Prefers the API's ProblemDetails text; falls back to a readable message. */
export function errorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong.';
  }
  if (error.status === 0) {
    return 'Cannot reach the API. Make sure the backend is running on http://localhost:5182.';
  }
  if (error.status === 429) {
    return 'Too many attempts. Please wait a minute and try again.';
  }
  const problem = error.error as ProblemDetails | null;
  return problem?.detail ?? problem?.title ?? `Request failed (${error.status}).`;
}

/** A submit failure split into a general message and per-field messages (keys in camelCase). */
export interface FormError {
  message: string;
  fields: Record<string, string>;
}

/** Turns an API error into something a form can show next to its inputs. */
export function formError(error: unknown): FormError {
  const fields: Record<string, string> = {};
  const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails | null) : null;

  for (const [key, messages] of Object.entries(problem?.errors ?? {})) {
    const field = key.charAt(0).toLowerCase() + key.slice(1);
    fields[field] = messages.join(' ');
  }

  const hasFieldErrors = Object.keys(fields).length > 0;
  return {
    message: hasFieldErrors ? 'Please fix the highlighted fields.' : errorMessage(error),
    fields,
  };
}
