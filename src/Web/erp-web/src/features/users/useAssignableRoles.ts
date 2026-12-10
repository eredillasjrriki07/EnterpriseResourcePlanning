'use client';

import { useMemo } from 'react';
import { useGetRolesWithPermissionsQuery } from '@/lib/api/rolesApi';
import type { RoleDetails } from '@/lib/api/types';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { Permissions } from '@/lib/permissions';

export interface AssignableRole {
    role: RoleDetails;
    grantable: boolean; // false when the role has a permission the signed-in person doesn't hold
}

export function useAssignableRoles() {
    const { me, can } = usePermissions();

    // Listing roles needs the permission to view roles
    const allowed = can(Permissions.RolesView);

    const { data, isLoading, isError, refetch } = useGetRolesWithPermissionsQuery(undefined, {
        skip: !allowed,
    });

    const held = useMemo(() => new Set(me?.permissions ?? []), [me]);

    const roles: AssignableRole[] = useMemo(
        () =>
            (data ?? []).map((role) => ({
                role,
                grantable: role.permissions.every((code) => held.has(code)),
            })),
        [data, held],
    );

    return { roles, allowed, isLoading: allowed && (isLoading || me === undefined), isError, refetch };
}