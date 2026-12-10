import { api } from './api';
import type { PagedResult, RoleDetails, RoleListItem } from './types';

export interface RolesQuery {
    text?: string;
    page?: number;
    size?: number; // the API accepts at most 100
}

export const rolesApi = api.injectEndpoints({
    endpoints: (build) => ({
        getRoles: build.query<PagedResult<RoleListItem>, RolesQuery>({
            query: (arg) => ({ url: '/roles', params: { size: 100, ...arg } }),
            providesTags: ['Roles'],
        }),

        getRole: build.query<RoleDetails, string>({
            query: (id) => `/roles/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'Role', id }],
        }),

        // Every role together with its permissions. The screens that let someone pick roles need
        // the permissions, to tell which roles the person may grant.
        getRolesWithPermissions: build.query<RoleDetails[], void>({
            async queryFn(_arg, _queryApi, _extraOptions, fetchWithBQ) {
                const list = await fetchWithBQ({ url: '/roles', params: { size: 100 } });

                if (list.error) return { error: list.error };

                const roles = (list.data as PagedResult<RoleListItem>).items;
                const results = await Promise.all(roles.map((role) => fetchWithBQ(`/roles/${role.id}`)));

                const failed = results.find((result) => result.error);

                if (failed?.error) return { error: failed.error };

                return { data: results.map((result) => result.data as RoleDetails) };
            },
            providesTags: ['Roles'],
        }),
    }),
});

export const { useGetRolesQuery, useGetRoleQuery, useGetRolesWithPermissionsQuery } = rolesApi;