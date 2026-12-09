import { api } from './api';
import type { MySession } from './types';

export const accountApi = api.injectEndpoints({
    endpoints: (build) => ({
        mySessions: build.query<MySession[], void>({
            query: () => '/me/sessions',
            providesTags: ['Sessions'],
        }),

        revokeMySession: build.mutation<void, string>({
            query: (id) => ({ url: `/me/sessions/${id}`, method: 'DELETE' }),
            invalidatesTags: ['Sessions'],
        }),
    }),
});

export const { useMySessionsQuery, useRevokeMySessionMutation } = accountApi;