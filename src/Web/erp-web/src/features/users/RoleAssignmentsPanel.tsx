'use client';

import { useState } from 'react';
import { toApiError } from '@/lib/api/errors';
import type { UserDetails } from '@/lib/api/types';
import { useAssignRoleMutation, useRevokeAssignmentMutation } from '@/lib/api/usersApi';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { Select } from '@/components/ui/Select';
import { Table, Td, Th, Tr } from '@/components/ui/Table';
import { useAssignableRoles } from './useAssignableRoles';

interface RoleAssignmentsPanelProps {
    user: UserDetails;
    canManage: boolean;
}

export function RoleAssignmentsPanel({ user, canManage }: RoleAssignmentsPanelProps) {
    const { roles, allowed: canViewRoles } = useAssignableRoles();
    const [assignRole, { isLoading: assigning, error: assignError }] = useAssignRoleMutation();
    const [revokeAssignment, { isLoading: removing, originalArgs, error: removeError }] =
        useRevokeAssignmentMutation();

    const [roleId, setRoleId] = useState('');

    const assignedIds = new Set(user.roleAssignments.map((assignment) => assignment.roleId));
    const roleById = new Map(roles.map(({ role }) => [role.id, role]));
    const available = roles.filter(({ role }) => !assignedIds.has(role.id));

    const error = assignError ?? removeError;

    async function onAssign() {
        if (!roleId) return;

        try {
            await assignRole({ userId: user.id, roleId }).unwrap();
            setRoleId('');
        } catch {
            // The error is shown above the table
        }
    }

    return (
        <Panel
            title="Role assignments"
            flush
            action={<span className="text-sm text-slate-500">Effective access is the union of all roles.</span>}
        >
            {error && (
                <div className="p-6 pb-0">
                    <Alert tone="error">{toApiError(error).title}</Alert>
                </div>
            )}

            <div className={error ? 'mt-6' : ''}>
                <Table>
                    <thead>
                        <tr>
                            <Th>Role</Th>
                            <Th>Scope</Th>
                            <Th className="text-right">
                                <span className="sr-only">Remove</span>
                            </Th>
                        </tr>
                    </thead>

                    <tbody>
                        {user.roleAssignments.length === 0 && (
                            <Tr>
                                <Td className="text-slate-500">No roles assigned.</Td>
                                <Td />
                                <Td />
                            </Tr>
                        )}

                        {user.roleAssignments.map((assignment) => (
                            <Tr key={assignment.assignmentId}>
                                <Td>
                                    <div className="flex items-center gap-2">
                                        <span className="font-semibold">{assignment.roleName}</span>
                                        {roleById.get(assignment.roleId)?.isSystem && <Badge>System</Badge>}
                                    </div>
                                </Td>

                                <Td>
                                    <Badge tone="blue">{assignment.scopeType}</Badge>
                                </Td>

                                <Td className="text-right">
                                    {canManage && (
                                        <Button
                                            variant="secondary"
                                            size="sm"
                                            loading={removing && originalArgs?.assignmentId === assignment.assignmentId}
                                            onClick={() =>
                                                revokeAssignment({ userId: user.id, assignmentId: assignment.assignmentId })
                                            }
                                        >
                                            Remove
                                        </Button>
                                    )}
                                </Td>
                            </Tr>
                        ))}
                    </tbody>
                </Table>
            </div>

            {canManage && canViewRoles && (
                <div className="border-t border-line bg-slate-50 p-6">
                    <div className="flex flex-wrap items-end gap-3">
                        <div className="min-w-[14rem] flex-1">
                            <Select label="Add a role" value={roleId} onChange={(event) => setRoleId(event.target.value)}>
                                <option value="">Choose a role</option>

                                {available.map(({ role, grantable }) => (
                                    <option key={role.id} value={role.id} disabled={!grantable}>
                                        {grantable ? role.name : `${role.name} (you cannot grant this role)`}
                                    </option>
                                ))}
                            </Select>
                        </div>

                        <Button loading={assigning} disabled={!roleId} onClick={onAssign}>
                            Assign role
                        </Button>
                    </div>
                </div>
            )}
        </Panel>
    );
}