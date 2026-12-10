'use client';

import { useMemo, useState } from 'react';
import { toApiError } from '@/lib/api/errors';
import { useGetPermissionsQuery } from '@/lib/api/permissionsApi';
import { useGetRolesWithPermissionsQuery } from '@/lib/api/rolesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { moduleOf } from '@/lib/permissionCodes';
import { Permissions } from '@/lib/permissions';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Card } from '@/components/ui/Card';
import { SearchInput } from '@/components/ui/SearchInput';
import { Select } from '@/components/ui/Select';
import { Spinner } from '@/components/ui/Spinner';
import { Table, Td, Th, Tr } from '@/components/ui/Table';

export function PermissionCatalogView() {
    const { can } = usePermissions();

    const { data, isLoading, isError, error, refetch } = useGetPermissionsQuery();

    // "Held by roles" needs the roles and their permissions, so only people who may view roles see it
    const canSeeRoles = can(Permissions.RolesView);
    const { data: roles, isError: rolesFailed } = useGetRolesWithPermissionsQuery(undefined, {
        skip: !canSeeRoles,
    });

    const [text, setText] = useState('');
    const [module, setModule] = useState('');

    const modules = useMemo(
        () => [...new Set((data ?? []).map((permission) => moduleOf(permission.code)))].sort(),
        [data],
    );

    // For each permission code, the names of the roles that hold it. Super Admin comes first.
    const rolesByCode = useMemo(() => {
        const map = new Map<string, string[]>();

        for (const role of roles ?? []) {
            for (const code of role.permissions) {
                map.set(code, [...(map.get(code) ?? []), role.name]);
            }
        }

        for (const names of map.values()) {
            names.sort((a, b) => Number(b === 'Super Admin') - Number(a === 'Super Admin') || a.localeCompare(b));
        }

        return map;
    }, [roles]);

    const filtered = useMemo(() => {
        const needle = text.trim().toLowerCase();

        return (data ?? []).filter(
            (permission) =>
                (!module || moduleOf(permission.code) === module) &&
                (!needle ||
                    permission.code.toLowerCase().includes(needle) ||
                    permission.description.toLowerCase().includes(needle)),
        );
    }, [data, text, module]);

    return (
        <Card>
            <div className="grid gap-3 p-4 md:grid-cols-[1fr_13rem]">
                <SearchInput
                    aria-label="Search permissions"
                    placeholder="Search by code or description"
                    value={text}
                    onChange={(event) => setText(event.target.value)}
                />

                <Select aria-label="Filter by module" value={module} onChange={(event) => setModule(event.target.value)}>
                    <option value="">All modules</option>
                    {modules.map((name) => (
                        <option key={name} value={name}>
                            {name}
                        </option>
                    ))}
                </Select>
            </div>

            {isLoading && (
                <div className="flex justify-center border-t border-line py-16 text-brand-700">
                    <Spinner className="h-7 w-7" />
                </div>
            )}

            {isError && (
                <div className="border-t border-line p-6">
                    <Alert
                        tone="error"
                        title="The catalog could not be loaded."
                        action={
                            <button type="button" onClick={() => refetch()} className="font-semibold underline">
                                Try again
                            </button>
                        }
                    >
                        {toApiError(error).title}
                    </Alert>
                </div>
            )}

            {data &&
                (filtered.length === 0 ? (
                    <p className="border-t border-line px-6 py-16 text-center text-slate-500">
                        No permissions match your search.
                    </p>
                ) : (
                    <Table>
                        <thead>
                            <tr>
                                <Th>Permission</Th>
                                <Th>Grants</Th>
                                {canSeeRoles && <Th>Held by roles</Th>}
                            </tr>
                        </thead>

                        <tbody>
                            {filtered.map((permission) => {
                                const holders = rolesByCode.get(permission.code) ?? [];

                                return (
                                    <Tr key={permission.code}>
                                        <Td className="align-top">
                                            <span className="font-mono text-xs text-teal-800">{permission.code}</span>
                                        </Td>

                                        <Td className="align-top">{permission.description}</Td>

                                        {canSeeRoles && (
                                            <Td className="align-top">
                                                {rolesFailed ? (
                                                    <span className="text-slate-500">—</span>
                                                ) : holders.length > 0 ? (
                                                    <div className="flex flex-wrap gap-1.5">
                                                        {holders.map((name) => (
                                                            <Badge key={name} tone="blue">
                                                                {name}
                                                            </Badge>
                                                        ))}
                                                    </div>
                                                ) : (
                                                    <span className="text-slate-500">No role</span>
                                                )}
                                            </Td>
                                        )}
                                    </Tr>
                                );
                            })}
                        </tbody>
                    </Table>
                ))}
        </Card>
    );
}