import { api } from './api';
import type { PagedResult, RoleDetails, RoleListItem } from './types';

export interface RolesQuery {
    text?: string;
    page?: number;
    size?: number; // the API accepts at most 100
}

export interface CreateRoleRequest {
    name: string;
    description: string;
    permissions: string[];
}

export interface CreateRoleResponse {
    roleId: string;
}

export interface UpdateRoleRequest {
    name: string;
    description: string;
    version: string;
}

export interface SetRolePermissionsRequest {
    permissions: string[];
    version: string;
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

        createRole: build.mutation<CreateRoleResponse, CreateRoleRequest>({
            query: (body) => ({ url: '/roles', method: 'POST', body }),
            invalidatesTags: ['Roles'],
        }),

        // Name and description. The permissions are a separate call.
        updateRole: build.mutation<void, { id: string } & UpdateRoleRequest>({
            query: ({ id, ...body }) => ({ url: `/roles/${id}`, method: 'PUT', body }),
            // Reload only when the save worked (see updateUser). The role name shows in the user lists and
            // on the user pages, so those refresh too.
            invalidatesTags: (_result, error, { id }) => (error ? [] : ['Roles', { type: 'Role', id }, 'Users', 'User']),
        }),

        // Replaces the whole permission set of the role
        setRolePermissions: build.mutation<void, { id: string } & SetRolePermissionsRequest>({
            query: ({ id, ...body }) => ({ url: `/roles/${id}/permissions`, method: 'PUT', body }),
            // 'Me', because the person may just have changed a role of their own
            invalidatesTags: (_result, error, { id }) => (error ? [] : ['Roles', { type: 'Role', id }, 'Me']),
        }),

        deleteRole: build.mutation<void, string>({
            query: (id) => ({ url: `/roles/${id}`, method: 'DELETE' }),
            invalidatesTags: ['Roles'],
        }),
    }),
});

export const {
    useGetRolesQuery,
    useGetRoleQuery,
    useGetRolesWithPermissionsQuery,
    useCreateRoleMutation,
    useUpdateRoleMutation,
    useSetRolePermissionsMutation,
    useDeleteRoleMutation,
} = rolesApi;