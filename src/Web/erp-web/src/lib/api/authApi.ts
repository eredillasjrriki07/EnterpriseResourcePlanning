import { signedOut, tokensReceived } from '@/lib/store/authSlice';
import { api } from './api';
import { refreshSession, toAuthTokens } from './refresh';
import type {
  AcceptInvitationRequest,
  ChangePasswordRequest,
  ForgotPasswordRequest,
  LoginRequest,
  Me,
  ResetPasswordRequest,
  TokenResponse,
} from './types';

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

    // Ends every session of the user, on every device, including this one
    logoutAll: build.mutation<void, void>({
      query: () => ({ url: '/auth/logout-all', method: 'POST' }),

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

          // The access token we hold may still say "must change password". Ask for a fresh one
          // (the current session stays valid after a password change).
          const refreshed = await refreshSession();

          if (refreshed.ok) {
            dispatch(tokensReceived(toAuthTokens(refreshed.tokens)));
            // The other sessions were ended, so the list of devices changed too
            dispatch(api.util.invalidateTags(['Me', 'Sessions']));
          }
        } catch {
          // The form shows the error
        }
      },
    }),

    // Public. The answer is always the same, whether or not the account exists.
    forgotPassword: build.mutation<void, ForgotPasswordRequest>({
      query: (body) => ({ url: '/auth/forgot-password', method: 'POST', body }),
    }),

    // Public. The token comes from the link in the email.
    resetPassword: build.mutation<void, ResetPasswordRequest>({
      query: (body) => ({ url: '/auth/reset-password', method: 'POST', body }),
    }),

    // Public. The token comes from the link in the invitation email.
    acceptInvitation: build.mutation<void, AcceptInvitationRequest>({
      query: (body) => ({ url: '/auth/accept-invitation', method: 'POST', body }),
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
  useLogoutAllMutation,
  useChangePasswordMutation,
  useForgotPasswordMutation,
  useResetPasswordMutation,
  useAcceptInvitationMutation,
  useMeQuery,
} = authApi;