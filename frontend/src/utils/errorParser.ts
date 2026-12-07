import type { SerializedError } from '@reduxjs/toolkit';
import type { FetchBaseQueryError } from '@reduxjs/toolkit/query';
import type { ProblemDetails } from '../types/api';

/**
 * Extracts a clean, user-friendly error message from an RTK Query error object,
 * including ASP.NET Core ProblemDetails and ValidationProblemDetails payloads.
 */
export function getApiErrorMessage(
  error: FetchBaseQueryError | SerializedError | undefined,
  fallbackMessage = 'Something went wrong. Please try again.'
): string {
  if (!error) {
    return fallbackMessage;
  }

  if ('status' in error) {
    if (error.status === 'FETCH_ERROR') {
      return 'Unable to reach the server. Please verify the API is running and try again.';
    }

    if (error.status === 'TIMEOUT_ERROR') {
      return 'The request timed out. Please try again.';
    }

    const data = error.data as ProblemDetails | string | undefined;
    if (typeof data === 'string' && data.trim().length > 0) {
      return data;
    }

    if (data && typeof data === 'object') {
      if (data.errors) {
        const firstFieldErrors = Object.values(data.errors).flat();
        if (firstFieldErrors.length > 0) {
          return firstFieldErrors.join(' ');
        }
      }

      if (data.detail) {
        return data.detail;
      }

      if (data.title) {
        return data.title;
      }
    }

    return `Request failed with status ${String(error.status)}.`;
  }

  return error.message || fallbackMessage;
}
