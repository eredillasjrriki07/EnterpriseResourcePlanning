import {
    fetchBaseQuery,
    type BaseQueryFn,
    type FetchArgs,
    type FetchBaseQueryError,
} from '@reduxjs/toolkit/query';
import { API_URL } from '@/lib/config';
import {
    passwordChangeRequired,
    signedOut,
    tokensReceived,
    type WithAuth,
} from '@/lib/store/authSlice';
import { refreshSession, toAuthTokens } from './refresh';

const rawBaseQuery = fetchBaseQuery({
    baseUrl: `${API_URL}/api/v1`,
    credentials: 'include', // needed so the browser sends the refresh cookie to the auth endpoints
    prepareHeaders: (headers, { getState }) => {
        const token = (getState() as WithAuth).auth.accessToken;

        if (token) {
            headers.set('Authorization', `Bearer ${token}`);
        }

        return headers;
    },
});

export const baseQueryWithReauth: BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError> = async (
    args,
    api,
    extraOptions,
) => {
    // A 401 only means "the token expired" when we actually sent a token. A failed login has none.
    const hadToken = (api.getState() as WithAuth).auth.accessToken !== null;

    let result = await rawBaseQuery(args, api, extraOptions);

    if (result.error?.status === 401 && hadToken) {
        const refreshed = await refreshSession();

        if (refreshed.ok) {
            api.dispatch(tokensReceived(toAuthTokens(refreshed.tokens)));
            result = await rawBaseQuery(args, api, extraOptions); // once more, with the new token
        } else if (refreshed.reason === 'unauthorized') {
            api.dispatch(signedOut()); // the session is over. The guards send the user to the login page.
        }
    }

    // The password must be changed first. Every other call fails until it is.
    if (result.error?.status === 403) {
        const body = result.error.data as { code?: string } | undefined;

        if (body?.code === 'auth.password_change_required') {
            api.dispatch(passwordChangeRequired());
        }
    }

    return result;
};