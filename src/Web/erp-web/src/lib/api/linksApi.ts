import { api } from './api';

export type LinkPurposeName = 'invitation' | 'password-reset';

export const linksApi = api.injectEndpoints({
    endpoints: (build) => ({
        // Asks whether the link from an email still works. Nothing is used up.
        // A POST, so the token travels in the body and never ends up in a log of addresses.
        checkLink: build.query<void, { purpose: LinkPurposeName; token: string }>({
            query: (body) => ({ url: '/auth/check-link', method: 'POST', body }),
            keepUnusedDataFor: 0, // every visit asks again
        }),
    }),
});

export const { useCheckLinkQuery } = linksApi;