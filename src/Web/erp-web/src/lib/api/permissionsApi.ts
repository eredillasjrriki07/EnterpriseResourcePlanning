import { api } from './api';
import type { PermissionInfo } from './types';

export const permissionsApi = api.injectEndpoints({
    endpoints: (build) => ({
        // The catalog. Permissions that no module declares any more are already left out.
        getPermissions: build.query<PermissionInfo[], void>({
            query: () => '/permissions',
            providesTags: ['Permissions'],
        }),
    }),
});

export const { useGetPermissionsQuery } = permissionsApi;