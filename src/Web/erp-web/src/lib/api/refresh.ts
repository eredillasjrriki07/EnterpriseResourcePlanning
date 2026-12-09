import { API_URL } from '@/lib/config';
import type { TokenResponse } from './types';
import { AuthTokens } from '@/lib/store/authSlice';

export type RefreshResult =
  | { ok: true; tokens: TokenResponse }
  // unauthorized = the session is over. unavailable = a network problem or a busy server: don't sign out.
  | { ok: false; reason: 'unauthorized' | 'unavailable' };

let inFlight: Promise<RefreshResult> | null = null;

// Many requests can fail with a 401 at the same moment, and a page load may ask twice in development.
// Only ONE refresh request is sent, and everyone waits for the same answer. (The API treats a
// refresh token that is used twice, too late, as theft, so this matters.)
export function refreshSession(): Promise<RefreshResult> {
  inFlight ??= doRefresh().finally(() => {
    inFlight = null;
  });

  return inFlight;
}

async function doRefresh(): Promise<RefreshResult> {
  try {
    // No body: the browser sends the HttpOnly refresh cookie by itself
    const response = await fetch(`${API_URL}/api/v1/auth/refresh`, {
      method: 'POST',
      credentials: 'include',
    });

    if (response.ok) {
      return { ok: true, tokens: (await response.json()) as TokenResponse };
    }

    // 401 or 400: the cookie is missing, expired, or revoked
    if (response.status === 401 || response.status === 400) {
      return { ok: false, reason: 'unauthorized' };
    }

    // 429 or a server error: not the user's fault
    return { ok: false, reason: 'unavailable' };
  } catch {
    return { ok: false, reason: 'unavailable' };
  }
}

export function toAuthTokens(tokens: TokenResponse): AuthTokens {
  return {
    accessToken: tokens.accessToken,
    accessTokenExpiresAt: tokens.accessTokenExpiresAt,
    mustChangePassword: tokens.mustChangePassword,
  };
}