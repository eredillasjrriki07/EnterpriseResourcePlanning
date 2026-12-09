'use client';

import { useState } from 'react';
import { useMySessionsQuery, useRevokeMySessionMutation } from '@/lib/api/accountApi';
import { useLogoutAllMutation } from '@/lib/api/authApi';
import { toApiError } from '@/lib/api/errors';
import { formatDate, formatDateTime } from '@/lib/format';
import { describeUserAgent } from '@/lib/userAgent';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { ConfirmDialog } from '@/components/ui/ConfirmDialog';
import { Panel } from '@/components/ui/Panel';
import { Spinner } from '@/components/ui/Spinner';
import { Table, Td, Th, Tr } from '@/components/ui/Table';

export function SessionsCard() {
    const { data, isLoading, isError, refetch } = useMySessionsQuery();
    const [revoke, { isLoading: revoking, originalArgs, error: revokeError }] = useRevokeMySessionMutation();
    const [logoutAll, { isLoading: signingOutAll }] = useLogoutAllMutation();
    const [confirming, setConfirming] = useState(false);

    // This device first, then the others (the API sends the newest first)
    const sessions = [...(data ?? [])].sort((a, b) => Number(b.isCurrent) - Number(a.isCurrent));

    return (
        <>
            <Panel
                title="Signed-in devices"
                description="If you do not recognize a device, revoke it and change your password."
                flush
                action={
                    <Button variant="secondary" onClick={() => setConfirming(true)}>
                        Sign out of all sessions
                    </Button>
                }
            >
                {revokeError && (
                    <div className="p-6 pb-0">
                        <Alert tone="error">{toApiError(revokeError).title}</Alert>
                    </div>
                )}

                {isLoading && (
                    <div className="flex justify-center py-10 text-brand-700">
                        <Spinner className="h-6 w-6" />
                    </div>
                )}

                {isError && (
                    <div className="p-6">
                        <Alert
                            tone="error"
                            title="Your devices could not be loaded."
                            action={
                                <button type="button" onClick={() => refetch()} className="font-semibold underline">
                                    Try again
                                </button>
                            }
                        />
                    </div>
                )}

                {data && (
                    <Table>
                        <thead>
                            <tr>
                                <Th>Device</Th>
                                <Th>IP address</Th>
                                <Th>Started</Th>
                                <Th>Expires</Th>
                                <Th className="text-right">Revoke</Th>
                            </tr>
                        </thead>

                        <tbody>
                            {sessions.map((session) => (
                                <Tr key={session.id}>
                                    <Td>
                                        <div className="flex items-center gap-2">
                                            <span className="font-semibold">{describeUserAgent(session.userAgent)}</span>
                                            {session.isCurrent && <Badge tone="green">This device</Badge>}
                                        </div>

                                        <p
                                            className="mt-0.5 max-w-xs truncate text-xs text-slate-500"
                                            title={session.userAgent ?? undefined}
                                        >
                                            {session.userAgent ?? 'No browser information'}
                                        </p>
                                    </Td>

                                    <Td className="font-mono text-xs">{session.ipAddress ?? '—'}</Td>
                                    <Td>{formatDateTime(session.createdAt)}</Td>
                                    <Td>{formatDate(session.absoluteExpiresAt)}</Td>

                                    <Td className="text-right">
                                        {session.isCurrent ? (
                                            <span className="text-slate-500">Current session</span>
                                        ) : (
                                            <Button
                                                variant="secondary"
                                                size="sm"
                                                loading={revoking && originalArgs === session.id}
                                                onClick={() => revoke(session.id)}
                                            >
                                                Revoke
                                            </Button>
                                        )}
                                    </Td>
                                </Tr>
                            ))}
                        </tbody>
                    </Table>
                )}
            </Panel>

            <ConfirmDialog
                open={confirming}
                title="Sign out of all sessions?"
                confirmLabel="Sign out everywhere"
                tone="danger"
                loading={signingOutAll}
                onConfirm={() => logoutAll()}
                onCancel={() => setConfirming(false)}
            >
                You will be signed out on this device and on every other device. You will need to sign in again.
            </ConfirmDialog>
        </>
    );
}