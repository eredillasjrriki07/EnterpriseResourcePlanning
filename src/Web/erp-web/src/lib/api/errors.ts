import type { FetchBaseQueryError } from '@reduxjs/toolkit/query';

export type ApiStatus = number | 'NETWORK' | 'UNKNOWN';

export interface ApiError {
  status: ApiStatus;
  code: string; // stable, for example "identity.email_taken". Branch on this, never on the text.
  title: string; // safe to show to the user
  traceId?: string; // lets support find the request in the logs
  fieldErrors: Record<string, string[]>; // for 400 validation errors, keyed by field name
}

// What the API's ProblemDetails body looks like
interface ProblemBody {
  title?: string;
  code?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

function isFetchBaseQueryError(error: unknown): error is FetchBaseQueryError {
  return typeof error === 'object' && error !== null && 'status' in error;
}

// "$.newPassword" and "NewPassword" both become "newPassword"
function normalizeFieldErrors(errors: Record<string, string[]> | undefined): Record<string, string[]> {
  const result: Record<string, string[]> = {};

  for (const [key, messages] of Object.entries(errors ?? {})) {
    const name = key.replace(/^\$\./, '');
    result[name.charAt(0).toLowerCase() + name.slice(1)] = messages;
  }

  return result;
}

export function toApiError(error: unknown): ApiError {
  if (isFetchBaseQueryError(error)) {
    if (typeof error.status === 'number') {
      const body = (error.data ?? {}) as ProblemBody;

      return {
        status: error.status,
        code: body.code ?? 'unknown',
        title: body.title ?? 'Something went wrong.',
        traceId: body.traceId,
        fieldErrors: normalizeFieldErrors(body.errors),
      };
    }

    // The server answered with something that isn't JSON (a proxy error page, for example)
    if (error.status === 'PARSING_ERROR') {
      return {
        status: error.originalStatus,
        code: 'response.unreadable',
        title: 'The server sent an answer that could not be read.',
        fieldErrors: {},
      };
    }

    return {
      status: 'NETWORK',
      code: 'network.error',
      title: 'Cannot reach the server. Check your connection and try again.',
      fieldErrors: {},
    };
  }

  return {
    status: 'UNKNOWN',
    code: 'unknown',
    title: 'Something went wrong.',
    fieldErrors: {},
  };
}

// The first message for a field, or undefined
export function fieldError(error: ApiError | null, field: string): string | undefined {
  return error?.fieldErrors[field]?.[0];
}