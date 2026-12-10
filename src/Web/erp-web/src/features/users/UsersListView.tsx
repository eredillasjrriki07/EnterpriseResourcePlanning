'use client';

import Link from 'next/link';
import { useState } from 'react';
import { ChevronRight, Plus } from 'lucide-react';
import { toApiError } from '@/lib/api/errors';
import { useGetRolesQuery } from '@/lib/api/rolesApi';
import type { UserStatus } from '@/lib/api/types';
import { useGetUsersQuery } from '@/lib/api/usersApi';
import { formatDateTime } from '@/lib/format';
import { useDebouncedValue } from '@/lib/hooks/useDebouncedValue';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { Permissions } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Alert } from '@/components/ui/Alert';
import { Avatar } from '@/components/ui/Avatar';
import { Badge } from '@/components/ui/Badge';
import { ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Pager } from '@/components/ui/Pager';
import { SearchInput } from '@/components/ui/SearchInput';
import { Select } from '@/components/ui/Select';
import { Spinner } from '@/components/ui/Spinner';
import { Table, Td, Th, Tr } from '@/components/ui/Table';
import { UserStatusBadge } from './UserStatusBadge';

export function UsersListView() {
    const { can } = usePermissions();

    const [text, setText] = useState('');
    const [status, setStatus] = useState<UserStatus | ''>('');
    const [roleId, setRoleId] = useState('');
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);

    // The search runs when the person stops typing
    const debouncedText = useDebouncedValue(text.trim());

    const { data, isLoading, isFetching, isError, error, refetch } = useGetUsersQuery({
        text: debouncedText,
        status: status || undefined,
        roleId: roleId || undefined,
        page,
        size,
    });

    // The role filter needs the permission to view roles
    const canFilterByRole = can(Permissions.RolesView);
    const { data: roles } = useGetRolesQuery({}, { skip: !canFilterByRole });

    return (
        <>
            <PageHeader
                title="Users"
                description="Invite people, manage their roles, and deactivate access."
                action={
                    can(Permissions.UsersInvite) && (
                        <ButtonLink href="/identity/users/new">
                            <Plus className="h-4 w-4" aria-hidden="true" />
                            Invite user
                        </ButtonLink>
                    )
                }
            />

            <Card>
                <div className="grid gap-3 p-4 md:grid-cols-[1fr_13rem_13rem]">
                    <SearchInput
                        aria-label="Search users"
                        placeholder="Search by name or email"
                        value={text}
                        onChange={(event) => {
                            setText(event.target.value);
                            setPage(1);
                        }}
                    />

                    <Select
                        aria-label="Filter by status"
                        value={status}
                        onChange={(event) => {
                            setStatus(event.target.value as UserStatus | '');
                            setPage(1);
                        }}
                    >
                        <option value="">All statuses</option>
                        <option value="Active">Active</option>
                        <option value="Invited">Invited</option>
                        <option value="Deactivated">Deactivated</option>
                    </Select>

                    {canFilterByRole && (
                        <Select
                            aria-label="Filter by role"
                            value={roleId}
                            onChange={(event) => {
                                setRoleId(event.target.value);
                                setPage(1);
                            }}
                        >
                            <option value="">All roles</option>
                            {roles?.items.map((role) => (
                                <option key={role.id} value={role.id}>
                                    {role.name}
                                </option>
                            ))}
                        </Select>
                    )}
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
                            title="The users could not be loaded."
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

                {data && (
                    <>
                        {data.items.length === 0 ? (
                            <p className="border-t border-line px-6 py-16 text-center text-slate-500">
                                No users match your filters.
                            </p>
                        ) : (
                            // The table stays on screen while a new page loads, a little faded
                            <div className={isFetching ? 'opacity-60 transition-opacity' : 'transition-opacity'}>
                                <Table>
                                    <thead>
                                        <tr>
                                            <Th>User</Th>
                                            <Th>Roles</Th>
                                            <Th>Status</Th>
                                            <Th>Last sign-in</Th>
                                            <Th className="w-12">
                                                <span className="sr-only">Open</span>
                                            </Th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        {data.items.map((user) => (
                                            <Tr key={user.id} className="hover:bg-slate-50">
                                                <Td>
                                                    <div className="flex items-center gap-3">
                                                        <Avatar name={user.displayName} muted={user.status === 'Deactivated'} />

                                                        <div className="min-w-0">
                                                            <Link
                                                                href={`/identity/users/${user.id}`}
                                                                className="block truncate font-semibold text-ink-900 hover:text-brand-700"
                                                            >
                                                                {user.displayName}
                                                            </Link>
                                                            <p className="truncate text-slate-500">{user.email}</p>
                                                        </div>
                                                    </div>
                                                </Td>

                                                <Td>
                                                    {user.roles.length > 0 ? (
                                                        <div className="flex flex-wrap gap-1.5">
                                                            {user.roles.map((role) => (
                                                                <Badge key={role} tone="blue">
                                                                    {role}
                                                                </Badge>
                                                            ))}
                                                        </div>
                                                    ) : (
                                                        <span className="text-slate-500">No roles</span>
                                                    )}
                                                </Td>

                                                <Td>
                                                    <div className="flex flex-wrap gap-1.5">
                                                        <UserStatusBadge status={user.status} />
                                                        {user.status === 'Active' && user.lockedUntil && <Badge tone="red">Locked</Badge>}
                                                    </div>
                                                </Td>

                                                <Td>{formatDateTime(user.lastLoginAt)}</Td>

                                                <Td className="text-right">
                                                    <Link
                                                        href={`/identity/users/${user.id}`}
                                                        aria-label={`Open ${user.displayName}`}
                                                        className="inline-flex text-slate-400 hover:text-brand-700"
                                                    >
                                                        <ChevronRight className="h-5 w-5" aria-hidden="true" />
                                                    </Link>
                                                </Td>
                                            </Tr>
                                        ))}
                                    </tbody>
                                </Table>
                            </div>
                        )}

                        <Pager
                            page={data.page}
                            size={data.size}
                            totalCount={data.totalCount}
                            itemCount={data.items.length}
                            onPageChange={setPage}
                            onSizeChange={(newSize) => {
                                setSize(newSize);
                                setPage(1);
                            }}
                        />
                    </>
                )}
            </Card>
        </>
    );
}