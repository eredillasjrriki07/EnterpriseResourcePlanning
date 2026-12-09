import { signedOut, tokensReceived } from '@/lib/store/authSlice';
import { api } from './api';
import { refreshSession, toAuthTokens } from './refresh';
import type { ChangePasswordRequest, LoginRequest, Me, TokenResponse } from './types';

export const authApi = api.injectEndpoints({
  endpoints: (build) => ({
    login: build.mutation<TokenResponse, LoginRequest>({
      query: (body) => ({ url: '/auth/login', method: 'POST', body }),

      async onQueryStarted(_, { dispatch, queryFulfilled }) {
        try {
          const { data } = await queryFulfilled;
          dispatch(tokensReceived(toAuthTokens(data)));
        } catch {
          // The form shows the error
        }
      },
    }),

    logout: build.mutation<void, void>({
      query: () => ({ url: '/auth/logout', method: 'POST' }),

      async onQueryStarted(_, { dispatch, queryFulfilled }) {
        try {
          await queryFulfilled;
        } catch {
          // Even if the call failed, this browser forgets the session
        }

        dispatch(signedOut());
      },
    }),

    changePassword: build.mutation<void, ChangePasswordRequest>({
      query: (body) => ({ url: '/auth/change-password', method: 'POST', body }),

      async onQueryStarted(_, { dispatch, queryFulfilled }) {
        try {
          await queryFulfilled;

          // The access token we hold still says "must change password". Ask for a fresh one
          // (the current session stays valid after a password change).
          const refreshed = await refreshSession();

          if (refreshed.ok) {
            dispatch(tokensReceived(toAuthTokens(refreshed.tokens)));
            dispatch(api.util.invalidateTags(['Me']));
          }
        } catch {
          // The form shows the error
        }
      },
    }),

    me: build.query<Me, void>({
      query: () => '/me',
      providesTags: ['Me'],
    }),
  }),
});

export const {
  useLoginMutation,
  useLogoutMutation,
  useChangePasswordMutation,
  useMeQuery,
} = authApi;