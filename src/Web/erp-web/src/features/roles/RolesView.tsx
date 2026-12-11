'use client';

import { skipToken } from '@reduxjs/toolkit/query';
import { usePathname, useRouter, useSearchParams } from 'next/navigation';
import { useMemo, useState } from 'react';
import { Plus } from 'lucide-react';
import { toApiError } from '@/lib/api/errors';
import { useGetPermissionsQuery } from '@/lib/api/permissionsApi';
import { useGetRoleQuery, useGetRolesQuery } from '@/lib/api/rolesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { Permissions } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Spinner } from '@/components/ui/Spinner';
import { RoleEditor } from './RoleEditor';
import { RoleList } from './RoleList';
import { useToast } from '@/lib/hooks/useToast';

function Loading() {
    return (
        <div className="flex justify-center py-16 text-brand-700">
            <Spinner className="h-7 w-7" />
        </div>
    );
}

export function RolesView() {
    const router = useRouter();
    const pathname = usePathname();
    const searchParams = useSearchParams();
    const { me, can } = usePermissions();
    const toast = useToast();

    const canManage = can(Permissions.RolesManage);
    const creating = canManage && searchParams.get('new') === '1';

    const { data: list, isLoading, isError, error, refetch } = useGetRolesQuery({});

    // The open role comes from the address. Without a valid one, the first role is shown.
    const requestedId = searchParams.get('role');
    const selectedId = creating
        ? null
        : (list?.items.find((role) => role.id === requestedId)?.id ?? list?.items[0]?.id ?? null);

    // currentData is empty while another role loads, so the editor never shows the previous role
    const {
        currentData: role,
        isError: roleError,
        refetch: refetchRole,
    } = useGetRoleQuery(selectedId ?? skipToken);

    // The catalog is needed to list the permissions
    const { data: catalog } = useGetPermissionsQuery(undefined, { skip: !can(Permissions.PermissionsView) });

    const held = useMemo(() => new Set(me?.permissions ?? []), [me]);

    // Bumped after "Reload", so the editor starts again from what the server holds
    const [reloads, setReloads] = useState(0);

    function select(id: string) {
        router.replace(`${pathname}?role=${id}`);
    }

    function created(id: string) {
        toast.success('Role created.');
        select(id);
    }

    function deleted() {
        toast.success('Role deleted.');
        router.replace(pathname);
    }

    async function reload() {
        await refetchRole();
        setReloads((count) => count + 1);
    }

    return (
        <>
            <PageHeader
                title="Roles"
                description="A role is a named set of permissions. Assign roles to users to grant access."
                action={
                    canManage && (
                        <Button onClick={() => router.replace(`${pathname}?new=1`)}>
                            <Plus className="h-4 w-4" aria-hidden="true" />
                            New role
                        </Button>
                    )
                }
            />

            {isLoading && <Loading />}

            {isError && (
                <Alert
                    tone="error"
                    title="The roles could not be loaded."
                    action={
                        <button type="button" onClick={() => refetch()} className="font-semibold underline">
                            Try again
                        </button>
                    }
                >
                    {toApiError(error).title}
                </Alert>
            )}

            {list && (
                <div className="grid items-start gap-6 lg:grid-cols-[18rem_minmax(0,1fr)]">
                    <RoleList roles={list.items} selectedId={selectedId} onSelect={select} />

                    <div className="min-w-0">
                        {creating ? (
                            <RoleEditor
                                key="new"
                                role={null}
                                catalog={catalog}
                                held={held}
                                canManage={canManage}
                                onCreated={created}
                                onDeleted={() => undefined}
                                onCancel={() => router.replace(pathname)}
                                onReload={() => undefined}
                            />
                        ) : role ? (
                            <RoleEditor
                                key={`${role.id}-${reloads}`}
                                role={role}
                                catalog={catalog}
                                held={held}
                                canManage={canManage}
                                onCreated={select}
                                onDeleted={deleted}
                                onCancel={() => undefined}
                                onReload={reload}
                            />
                        ) : roleError ? (
                            <Alert
                                tone="error"
                                title="The role could not be loaded."
                                action={
                                    <button type="button" onClick={() => refetchRole()} className="font-semibold underline">
                                        Try again
                                    </button>
                                }
                            />
                        ) : selectedId ? (
                            <Loading />
                        ) : (
                            <PlaceholderPanel title="There are no roles yet">
                                Create the first role with the New role button.
                            </PlaceholderPanel>
                        )}
                    </div>
                </div>
            )}
        </>
    );
}