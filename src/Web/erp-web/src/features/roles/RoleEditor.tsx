'use client';

import { useState } from 'react';
import { fieldError, toApiError, type ApiError } from '@/lib/api/errors';
import {
    rolesApi,
    useCreateRoleMutation,
    useDeleteRoleMutation,
    useSetRolePermissionsMutation,
    useUpdateRoleMutation,
} from '@/lib/api/rolesApi';
import type { PermissionInfo, RoleDetails } from '@/lib/api/types';
import { useAppDispatch } from '@/lib/store/hooks';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { ConfirmDialog } from '@/components/ui/ConfirmDialog';
import { TextField } from '@/components/ui/TextField';
import { PermissionPicker } from './PermissionPicker';

// The name of the role that always holds every permission. It is a constant in the API.
const SUPER_ADMIN_ROLE = 'Super Admin';

function sameSet(selected: ReadonlySet<string>, codes: readonly string[]): boolean {
    return selected.size === codes.length && codes.every((code) => selected.has(code));
}

interface RoleEditorProps {
    role: RoleDetails | null; // null means "create a new role"
    catalog: PermissionInfo[] | undefined; // undefined when the person may not view the catalog
    held: ReadonlySet<string>; // the permissions the signed-in person holds
    canManage: boolean;
    onCreated: (roleId: string) => void;
    onDeleted: () => void;
    onCancel: () => void; // only used while creating
    onReload: () => void;
}

export function RoleEditor({
    role,
    catalog,
    held,
    canManage,
    onCreated,
    onDeleted,
    onCancel,
    onReload,
}: RoleEditorProps) {
    const dispatch = useAppDispatch();

    const [createRole, { isLoading: creating }] = useCreateRoleMutation();
    const [updateRole, { isLoading: updating }] = useUpdateRoleMutation();
    const [setPermissions, { isLoading: settingPermissions }] = useSetRolePermissionsMutation();
    const [deleteRole, { isLoading: deleting }] = useDeleteRoleMutation();

    const [name, setName] = useState(role?.name ?? '');
    const [description, setDescription] = useState(role?.description ?? '');
    const [selected, setSelected] = useState<Set<string>>(() => new Set(role?.permissions ?? []));
    const [error, setError] = useState<ApiError | null>(null);
    const [saved, setSaved] = useState(false);
    const [confirmDelete, setConfirmDelete] = useState(false);

    const isSystem = role?.isSystem ?? false;
    const superAdmin = isSystem && role?.name === SUPER_ADMIN_ROLE;
    const saving = creating || updating || settingPermissions;

    // Without the catalog we can show the role's own permissions, but not change them
    const catalogMissing = catalog === undefined;
    const pickerItems: PermissionInfo[] =
        catalog ?? (role ? role.permissions.map((code) => ({ code, description: '', isObsolete: false })) : []);
    const permissionsLocked = !canManage || superAdmin || catalogMissing;

    // "Changed" means different from what the server holds now
    const detailsChanged =
        role !== null && (name.trim() !== role.name || description.trim() !== role.description);
    const permissionsChanged = role !== null && !sameSet(selected, role.permissions);
    const dirty = role === null ? name.trim().length > 0 : detailsChanged || permissionsChanged;

    function toggle(code: string) {
        setSaved(false);

        setSelected((current) => {
            const next = new Set(current);

            if (next.has(code)) {
                next.delete(code);
            } else {
                next.add(code);
            }

            return next;
        });
    }

    function discard() {
        setName(role?.name ?? '');
        setDescription(role?.description ?? '');
        setSelected(new Set(role?.permissions ?? []));
        setError(null);
        setSaved(false);
    }

    // Changing the name or description gives the role a new version. The permissions call needs it.
    async function fetchFreshVersion(roleId: string): Promise<string> {
        const request = dispatch(rolesApi.endpoints.getRole.initiate(roleId, { forceRefetch: true }));

        try {
            return (await request.unwrap()).version;
        } finally {
            request.unsubscribe();
        }
    }

    async function onSave() {
        setError(null);
        setSaved(false);

        try {
            if (role === null) {
                const created = await createRole({
                    name: name.trim(),
                    description: description.trim(),
                    permissions: [...selected],
                }).unwrap();

                onCreated(created.roleId);
                return;
            }

            let version = role.version;

            if (detailsChanged) {
                await updateRole({
                    id: role.id,
                    name: name.trim(),
                    description: description.trim(),
                    version,
                }).unwrap();

                version = await fetchFreshVersion(role.id);
            }

            if (permissionsChanged && !superAdmin) {
                await setPermissions({ id: role.id, permissions: [...selected], version }).unwrap();
            }

            setSaved(true);
        } catch (err) {
            setError(toApiError(err));
        }
    }

    async function onDelete() {
        if (role === null) return;

        setError(null);

        try {
            await deleteRole(role.id).unwrap();
            setConfirmDelete(false);
            onDeleted();
        } catch (err) {
            setConfirmDelete(false);
            setError(toApiError(err));
        }
    }

    // Some errors belong under one field
    const nameError =
        error?.code === 'identity.role_name_taken' || error?.code === 'identity.invalid_role_name'
            ? error.title
            : fieldError(error, 'name');

    const descriptionError =
        error?.code === 'identity.invalid_role_description' ? error.title : fieldError(error, 'description');

    const conflict = error?.code === 'identity.concurrency_conflict';
    const generalError = error !== null && !conflict && !nameError && !descriptionError;

    return (
        <div className="space-y-6">
            {saved && <Alert tone="success">Saved.</Alert>}

            {conflict && (
                <Alert
                    tone="warning"
                    action={
                        <button type="button" onClick={onReload} className="font-semibold underline">
                            Reload
                        </button>
                    }
                >
                    Someone else changed this role while you were editing. Reload to see the latest version.
                </Alert>
            )}

            {generalError && <Alert tone="error">{fieldError(error, 'permissions') ?? error.title}</Alert>}

            {superAdmin && (
                <Alert tone="info">
                    Super Admin always holds every permission, so its permissions cannot be changed.
                </Alert>
            )}

            {canManage && catalogMissing && !superAdmin && (
                <Alert tone="info">
                    You do not have permission to view the permission catalog, so permissions cannot be changed here.
                </Alert>
            )}

            <Card>
                <div className="flex items-center gap-3 border-b border-line px-6 py-4">
                    <h2 className="text-xl font-bold">{role ? role.name : 'New role'}</h2>
                    {isSystem && <Badge>System role</Badge>}
                </div>

                <div className="p-6">
                    <div className="grid gap-5 sm:grid-cols-2">
                        <TextField
                            label="Name"
                            value={name}
                            readOnly={isSystem || !canManage}
                            onChange={(event) => {
                                setName(event.target.value);
                                setSaved(false);
                            }}
                            error={nameError}
                        />

                        <TextField
                            label="Description"
                            value={description}
                            readOnly={!canManage}
                            onChange={(event) => {
                                setDescription(event.target.value);
                                setSaved(false);
                            }}
                            error={descriptionError}
                        />
                    </div>

                    {isSystem && (
                        <p className="mt-4 text-sm text-slate-500">System roles cannot be renamed or deleted.</p>
                    )}
                </div>
            </Card>

            <section>
                <div className="mb-3 flex flex-wrap items-end justify-between gap-2">
                    <h3 className="text-lg font-bold">Permissions</h3>
                    <p className="text-sm text-slate-500">You can only grant permissions you hold yourself.</p>
                </div>

                <PermissionPicker
                    permissions={pickerItems}
                    selected={selected}
                    held={held}
                    readOnly={permissionsLocked}
                    onToggle={toggle}
                />
            </section>

            {canManage && (
                <Card className="flex flex-wrap items-center justify-between gap-4 p-5">
                    <div>
                        {role && (
                            <>
                                <Button variant="danger" disabled={isSystem} onClick={() => setConfirmDelete(true)}>
                                    Delete role
                                </Button>

                                {isSystem && <p className="mt-2 text-sm text-slate-500">System roles cannot be deleted.</p>}
                            </>
                        )}
                    </div>

                    <div className="flex gap-3">
                        {role ? (
                            <Button variant="secondary" disabled={!dirty || saving} onClick={discard}>
                                Discard
                            </Button>
                        ) : (
                            <Button variant="secondary" disabled={saving} onClick={onCancel}>
                                Cancel
                            </Button>
                        )}

                        <Button loading={saving} disabled={!dirty} onClick={onSave}>
                            {role ? 'Save changes' : 'Create role'}
                        </Button>
                    </div>
                </Card>
            )}

            {role && (
                <ConfirmDialog
                    open={confirmDelete}
                    title={`Delete ${role.name}?`}
                    confirmLabel="Delete role"
                    tone="danger"
                    loading={deleting}
                    onConfirm={onDelete}
                    onCancel={() => setConfirmDelete(false)}
                >
                    This cannot be undone. A role that is still assigned to users cannot be deleted. Remove it from
                    them first.
                </ConfirmDialog>
            )}
        </div>
    );
} 