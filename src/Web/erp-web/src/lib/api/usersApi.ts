import { api } from './api';
import type {
    AssignRoleResponse,
    InviteUserRequest,
    InviteUserResponse,
    PagedResult,
    UpdateUserRequest,
    UserDetails,
    UserListItem,
    UserSession,
    UserStatus,
} from './types';

export interface UsersQuery {
    text?: string;
    status?: UserStatus;
    roleId?: string;
    page: number;
    size: number;
}

export const usersApi = api.injectEndpoints({
    endpoints: (build) => ({
        getUsers: build.query<PagedResult<UserListItem>, UsersQuery>({
            // Empty values are left out of the address
            query: ({ text, status, roleId, page, size }) => ({
                url: '/users',
                params: { text: text || undefined, status, roleId, page, size },
            }),
            providesTags: ['Users'],
        }),

        getUser: build.query<UserDetails, string>({
            query: (id) => `/users/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'User', id }],
        }),

        inviteUser: build.mutation<InviteUserResponse, InviteUserRequest>({
            query: (body) => ({ url: '/users', method: 'POST', body }),
            invalidatesTags: ['Users'],
        }),
        
        updateUser: build.mutation<void, { id: string } & UpdateUserRequest>({
            query: ({ id, ...body }) => ({ url: `/users/${id}`, method: 'PUT', body }),
            // Reload only when the save worked. After a failed save (a conflict, for example) the screen
            // must keep what the person typed and the message, so nothing is reloaded.
            invalidatesTags: (_result, error, { id }) => (error ? [] : ['Users', { type: 'User', id }]),
        }),

        resendInvitation: build.mutation<void, string>({
            query: (id) => ({ url: `/users/${id}/resend-invitation`, method: 'POST' }),
        }),

        deactivateUser: build.mutation<void, string>({
            query: (id) => ({ url: `/users/${id}/deactivate`, method: 'POST' }),
            // Deactivating also ends the user's sessions
            invalidatesTags: (_result, _error, id) => [
                'Users',
                { type: 'User', id },
                { type: 'UserSessions', id },
            ],
        }),

        reactivateUser: build.mutation<void, string>({
            query: (id) => ({ url: `/users/${id}/reactivate`, method: 'POST' }),
            invalidatesTags: (_result, _error, id) => ['Users', { type: 'User', id }],
        }),

        unlockUser: build.mutation<void, string>({
            query: (id) => ({ url: `/users/${id}/unlock`, method: 'POST' }),
            invalidatesTags: (_result, _error, id) => ['Users', { type: 'User', id }],
        }),

        assignRole: build.mutation<AssignRoleResponse, { userId: string; roleId: string }>({
            query: ({ userId, roleId }) => ({
                url: `/users/${userId}/role-assignments`,
                method: 'POST',
                body: { roleId },
            }),
            // 'Me' too, because the person may have just changed their own roles
            invalidatesTags: (_result, _error, { userId }) => ['Users', 'Me', { type: 'User', id: userId }],
        }),

        revokeAssignment: build.mutation<void, { userId: string; assignmentId: string }>({
            query: ({ userId, assignmentId }) => ({
                url: `/users/${userId}/role-assignments/${assignmentId}`,
                method: 'DELETE',
            }),
            invalidatesTags: (_result, _error, { userId }) => ['Users', 'Me', { type: 'User', id: userId }],
        }),

        getUserSessions: build.query<UserSession[], string>({
            query: (id) => `/users/${id}/sessions`,
            providesTags: (_result, _error, id) => [{ type: 'UserSessions', id }],
        }),

        revokeUserSession: build.mutation<void, { userId: string; sessionId: string }>({
            query: ({ userId, sessionId }) => ({
                url: `/users/${userId}/sessions/${sessionId}`,
                method: 'DELETE',
            }),
            invalidatesTags: (_result, _error, { userId }) => [{ type: 'UserSessions', id: userId }],
        }),

        revokeAllUserSessions: build.mutation<void, string>({
            query: (id) => ({ url: `/users/${id}/sessions`, method: 'DELETE' }),
            invalidatesTags: (_result, _error, id) => [{ type: 'UserSessions', id }],
        }),
    }),
});

export const {
    useGetUsersQuery,
    useGetUserQuery,
    useInviteUserMutation,
    useUpdateUserMutation,
    useResendInvitationMutation,
    useDeactivateUserMutation,
    useReactivateUserMutation,
    useUnlockUserMutation,
    useAssignRoleMutation,
    useRevokeAssignmentMutation,
    useGetUserSessionsQuery,
    useRevokeUserSessionMutation,
    useRevokeAllUserSessionsMutation,
} = usersApi;