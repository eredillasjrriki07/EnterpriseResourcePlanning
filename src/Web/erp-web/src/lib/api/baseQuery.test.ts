// @vitest-environment node
import { HttpResponse, http } from 'msw';
import { setupServer } from 'msw/node';
import { afterAll, afterEach, beforeAll, describe, expect, it } from 'vitest';
import { API_URL } from '@/lib/config';
import { tokensReceived } from '@/lib/store/authSlice';
import { makeStore } from '@/lib/store/store';
import { authApi } from './authApi';

const meUrl = `${API_URL}/api/v1/me`;
const refreshUrl = `${API_URL}/api/v1/auth/refresh`;
const loginUrl = `${API_URL}/api/v1/auth/login`;

const me = {
    id: 'u1',
    email: 'amara@example.com',
    displayName: 'Amara Santos',
    status: 'Active',
    mustChangePassword: false,
    lastLoginAt: null,
    roles: [],
    permissions: [],
};

const newTokens = {
    accessToken: 'new-token',
    accessTokenExpiresAt: '2026-12-13T10:30:00Z',
    mustChangePassword: false,
};

const server = setupServer();

beforeAll(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => server.resetHandlers());
afterAll(() => server.close());

function signedInStore() {
    const store = makeStore();

    store.dispatch(
        tokensReceived({
            accessToken: 'old-token',
            accessTokenExpiresAt: '2026-12-13T10:00:00Z',
            mustChangePassword: false,
        }),
    );

    return store;
}

async function loadMe(store: ReturnType<typeof makeStore>) {
    const request = store.dispatch(authApi.endpoints.me.initiate(undefined, { forceRefetch: true }));
    const result = await request;

    request.unsubscribe();

    return result;
}

describe('the API client', () => {
    it('sends the access token with every request', async () => {
        let header: string | null = null;

        server.use(
            http.get(meUrl, ({ request }) => {
                header = request.headers.get('authorization');
                return HttpResponse.json(me);
            }),
        );

        const result = await loadMe(signedInStore());

        expect(header).toBe('Bearer old-token');
        expect(result.data?.displayName).toBe('Amara Santos');
    });

    it('refreshes once and repeats the call when the token has expired', async () => {
        let refreshCalls = 0;

        server.use(
            http.get(meUrl, ({ request }) =>
                request.headers.get('authorization') === 'Bearer new-token'
                    ? HttpResponse.json(me)
                    : HttpResponse.json({ code: 'auth.unauthorized' }, { status: 401 }),
            ),
            http.post(refreshUrl, () => {
                refreshCalls++;
                return HttpResponse.json(newTokens);
            }),
        );

        const store = signedInStore();
        const result = await loadMe(store);

        expect(result.data?.displayName).toBe('Amara Santos');
        expect(refreshCalls).toBe(1);
        expect(store.getState().auth.accessToken).toBe('new-token');
    });

    it('signs the person out when the refresh is refused', async () => {
        server.use(
            http.get(meUrl, () => HttpResponse.json({ code: 'auth.unauthorized' }, { status: 401 })),
            http.post(refreshUrl, () => HttpResponse.json({ code: 'auth.invalid_refresh_token' }, { status: 401 })),
        );

        const store = signedInStore();
        const result = await loadMe(store);

        expect(result.error).toMatchObject({ status: 401 });
        expect(store.getState().auth).toMatchObject({ status: 'anonymous', accessToken: null });
    });

    it('does NOT sign the person out when the server is only unavailable', async () => {
        server.use(
            http.get(meUrl, () => HttpResponse.json({ code: 'auth.unauthorized' }, { status: 401 })),
            http.post(refreshUrl, () => HttpResponse.json({ code: 'x' }, { status: 503 })),
        );

        const store = signedInStore();

        await loadMe(store);

        expect(store.getState().auth.status).toBe('authenticated');
    });

    it('does not try to refresh after a failed sign-in (there was no token to expire)', async () => {
        let refreshCalls = 0;

        server.use(
            http.post(loginUrl, () => HttpResponse.json({ code: 'auth.invalid_credentials' }, { status: 401 })),
            http.post(refreshUrl, () => {
                refreshCalls++;
                return HttpResponse.json(newTokens);
            }),
        );

        const store = makeStore();
        const result = await store.dispatch(authApi.endpoints.login.initiate({ email: 'a@b.com', password: 'wrong' }));

        expect('error' in result && result.error).toMatchObject({ status: 401 });
        expect(refreshCalls).toBe(0);
    });

    it('remembers that the password must be changed first', async () => {
        server.use(
            http.get(meUrl, () =>
                HttpResponse.json({ code: 'auth.password_change_required', title: 'Change your password.' }, { status: 403 }),
            ),
        );

        const store = signedInStore();

        await loadMe(store);

        expect(store.getState().auth.mustChangePassword).toBe(true);
    });
});