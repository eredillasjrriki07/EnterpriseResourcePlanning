import type { FetchBaseQueryError } from '@reduxjs/toolkit/query';
import { describe, expect, it } from 'vitest';
import { fieldError, toApiError } from './errors';

describe('toApiError', () => {
    it('reads the common error format and cleans up the field names', () => {
        const error: FetchBaseQueryError = {
            status: 400,
            data: {
                title: 'Bad input',
                code: 'validation.failed',
                traceId: 'abc123',
                errors: { '$.newPassword': ['Too short'], Password: ['Too weak'] },
            },
        };

        const result = toApiError(error);

        expect(result).toMatchObject({ status: 400, code: 'validation.failed', title: 'Bad input', traceId: 'abc123' });
        expect(result.fieldErrors).toEqual({ newPassword: ['Too short'], password: ['Too weak'] });
    });

    it('uses safe defaults when the body has no details', () => {
        const result = toApiError({ status: 500, data: undefined } satisfies FetchBaseQueryError);

        expect(result).toMatchObject({ status: 500, code: 'unknown', title: 'Something went wrong.' });
    });

    it('reports a network failure', () => {
        const result = toApiError({ status: 'FETCH_ERROR', error: 'Failed to fetch' } satisfies FetchBaseQueryError);

        expect(result).toMatchObject({ status: 'NETWORK', code: 'network.error' });
    });

    it('reports an answer that is not JSON', () => {
        const result = toApiError({
            status: 'PARSING_ERROR',
            originalStatus: 502,
            data: '<html>Bad gateway</html>',
            error: 'Unexpected token <',
        } satisfies FetchBaseQueryError);

        expect(result).toMatchObject({ status: 502, code: 'response.unreadable' });
    });

    it('copes with something that is not a request error', () => {
        expect(toApiError(new Error('boom'))).toMatchObject({ status: 'UNKNOWN', code: 'unknown' });
    });
});

describe('fieldError', () => {
    it('returns the first message of a field', () => {
        const error = toApiError({
            status: 400,
            data: { errors: { password: ['First', 'Second'] } },
        } satisfies FetchBaseQueryError);

        expect(fieldError(error, 'password')).toBe('First');
    });

    it('returns nothing when there is no message', () => {
        expect(fieldError(null, 'password')).toBeUndefined();
        expect(fieldError(toApiError(new Error('x')), 'password')).toBeUndefined();
    });
});