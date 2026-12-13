import { describe, expect, it } from 'vitest';
import reducer, { passwordChangeRequired, signedOut, tokensReceived } from './authSlice';
import { makeStore } from './store';
import toasts, { toastAdded, toastDismissed } from './toastsSlice';

const tokens = {
    accessToken: 'token',
    accessTokenExpiresAt: '2026-12-13T10:15:00Z',
    mustChangePassword: true,
};

describe('auth slice', () => {
    it('starts as "unknown", before the API has been asked', () => {
        const state = reducer(undefined, { type: 'init' });

        expect(state).toMatchObject({ status: 'unknown', accessToken: null, mustChangePassword: false });
    });

    it('is authenticated after tokens arrive, and keeps the password flag', () => {
        const state = reducer(undefined, tokensReceived(tokens));

        expect(state).toMatchObject({ status: 'authenticated', accessToken: 'token', mustChangePassword: true });
    });

    it('can be told that the password must be changed', () => {
        const signedIn = reducer(undefined, tokensReceived({ ...tokens, mustChangePassword: false }));

        expect(reducer(signedIn, passwordChangeRequired()).mustChangePassword).toBe(true);
    });

    it('is anonymous, with no token, after signing out', () => {
        const state = reducer(reducer(undefined, tokensReceived(tokens)), signedOut());

        expect(state).toMatchObject({ status: 'anonymous', accessToken: null, mustChangePassword: false });
    });
});

describe('toasts slice', () => {
    it('keeps at most four, and drops the oldest', () => {
        let state = toasts(undefined, { type: 'init' });

        for (const message of ['1', '2', '3', '4', '5']) {
            state = toasts(state, toastAdded('info', message));
        }

        expect(state.map((toast) => toast.message)).toEqual(['2', '3', '4', '5']);
    });

    it('dismisses one by its id', () => {
        let state = toasts(undefined, toastAdded('success', 'Saved.'));
        state = toasts(state, toastAdded('error', 'Failed.'));

        state = toasts(state, toastDismissed(state[0].id));

        expect(state.map((toast) => toast.message)).toEqual(['Failed.']);
    });
});

describe('store', () => {
    it('forgets everything when someone signs out', () => {
        const store = makeStore();

        store.dispatch(tokensReceived(tokens));
        store.dispatch(toastAdded('success', 'Saved.'));
        store.dispatch(signedOut());

        const state = store.getState();

        expect(state.auth).toMatchObject({ status: 'anonymous', accessToken: null });
        expect(state.toasts).toEqual([]);
    });

    it('gives every store its own state', () => {
        const first = makeStore();
        const second = makeStore();

        first.dispatch(tokensReceived(tokens));

        expect(second.getState().auth.status).toBe('unknown');
    });
});