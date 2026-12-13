// @vitest-environment node
import { HttpResponse, http } from 'msw';
import { setupServer } from 'msw/node';
import { afterAll, afterEach, beforeAll, describe, expect, it } from 'vitest';
import { API_URL } from '@/lib/config';
import { refreshSession } from './refresh';

const refreshUrl = `${API_URL}/api/v1/auth/refresh`;

const tokens = {
    accessToken: 'new-token',
    accessTokenExpiresAt: '2026-12-13T10:15:00Z',
    mustChangePassword: false,
};

const server = setupServer();

beforeAll(() => server.listen({ onUnhandledRequest: 'error' }));
afterEach(() => server.resetHandlers());
afterAll(() => server.close());

describe('refreshSession', () => {
    it('sends ONE request when many callers ask at the same moment', async () => {
        let calls = 0;

        server.use(
            http.post(refreshUrl, async () => {
                calls++;
                await new Promise((resolve) => setTimeout(resolve, 20));
                return HttpResponse.json(tokens);
            }),
        );

        const results = await Promise.all([refreshSession(), refreshSession(), refreshSession()]);

        expect(calls).toBe(1);
        expect(results.every((result) => result.ok)).toBe(true);
    });

    it('asks again once the first answer has arrived', async () => {
        let calls = 0;

        server.use(
            http.post(refreshUrl, () => {
                calls++;
                return HttpResponse.json(tokens);
            }),
        );

        await refreshSession();
        await refreshSession();

        expect(calls).toBe(2);
    });

    it.each([400, 401])('says "unauthorized" for a %i answer', async (status) => {
        server.use(http.post(refreshUrl, () => HttpResponse.json({ code: 'x' }, { status })));

        expect(await refreshSession()).toEqual({ ok: false, reason: 'unauthorized' });
    });

    it.each([429, 500, 503])('says "unavailable" for a %i answer, so nobody is signed out', async (status) => {
        server.use(http.post(refreshUrl, () => HttpResponse.json({ code: 'x' }, { status })));

        expect(await refreshSession()).toEqual({ ok: false, reason: 'unavailable' });
    });

    it('says "unavailable" when the network fails', async () => {
        server.use(http.post(refreshUrl, () => HttpResponse.error()));

        expect(await refreshSession()).toEqual({ ok: false, reason: 'unavailable' });
    });
});