import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { ProblemDetails } from '../models/metering-point.model';

export function extractProblemMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const payload = error.error as ProblemDetails | string | null | undefined;
    if (payload && typeof payload === 'object') {
      if (payload.errors) {
        const firstFieldErrors = Object.values(payload.errors).flat();
        if (firstFieldErrors.length > 0) {
          return firstFieldErrors.join(' ');
        }
      }
      if (payload.detail) {
        return payload.detail;
      }
      if (payload.title) {
        return payload.title;
      }
    }
    if (typeof payload === 'string' && payload.trim().length > 0) {
      return payload;
    }
    return error.message || `Request failed with status ${error.status}.`;
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'An unexpected error occurred.';
}

export const problemDetailsInterceptor: HttpInterceptorFn = (req, next) =>
  next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        const detail = extractProblemMessage(error);
        const normalizedBody: ProblemDetails =
          error.error && typeof error.error === 'object'
            ? { ...(error.error as ProblemDetails), detail }
            : { title: error.statusText || 'Request failed', status: error.status, detail };

        return throwError(
          () =>
            new HttpErrorResponse({
              error: normalizedBody,
              headers: error.headers,
              status: error.status,
              statusText: error.statusText,
              url: error.url ?? undefined,
              redirected: error.redirected,
            }),
        );
      }
      return throwError(() => error);
    }),
  );
