import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

// unknown   = we haven't asked the API yet (the page just loaded)
// anonymous = nobody is signed in
export type AuthStatus = 'unknown' | 'authenticated' | 'anonymous';

export interface AuthState {
  status: AuthStatus;
  accessToken: string | null; // memory only. It is never written to localStorage.
  accessTokenExpiresAt: string | null;
  mustChangePassword: boolean;
}

export interface AuthTokens {
  accessToken: string;
  accessTokenExpiresAt: string;
  mustChangePassword: boolean;
}

// What the API layer needs to read from the store, without importing the whole store
export type WithAuth = { auth: AuthState };

const initialState: AuthState = {
  status: 'unknown',
  accessToken: null,
  accessTokenExpiresAt: null,
  mustChangePassword: false,
};

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    tokensReceived(state, action: PayloadAction<AuthTokens>) {
      state.status = 'authenticated';
      state.accessToken = action.payload.accessToken;
      state.accessTokenExpiresAt = action.payload.accessTokenExpiresAt;
      state.mustChangePassword = action.payload.mustChangePassword;
    },

    // The API said "change your password first" (403 auth.password_change_required)
    passwordChangeRequired(state) {
      state.mustChangePassword = true;
    },

    // Back to "nobody is signed in". The store also clears every cached answer (see store.ts).
    signedOut: () => ({ ...initialState, status: 'anonymous' as const }),
  },
});

export const { tokensReceived, passwordChangeRequired, signedOut } = authSlice.actions;
export default authSlice.reducer;