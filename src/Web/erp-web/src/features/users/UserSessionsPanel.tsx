'use client';

import { toApiError } from '@/lib/api/errors';
import { useGetUserSessionsQuery, useRevokeUserSessionMutation } from '@/lib/api/usersApi';
import { formatDate, formatDateTime } from '@/lib/format';
import { describeUserAgent } from '@/lib/userAgent';
import { Alert } from '@/components/ui/Alert';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { Spinner } from '@/components/ui/Spinner';
import { Table, Td, Th, Tr } from '@/components/ui/Table';

export function UserSessionsPanel({ userId }: { userId: string }) {
    const { data, isLoading, isError, refetch } = useGetUserSessionsQuery(userId);
    const [revoke, { isLoading: revoking, originalArgs, error }] = useRevokeUserSessionMutation();

    return (
        <Panel title="Active sessions" description="Revoking a session signs that device out." flush>
            {error && (
                <div className="p-6 pb-0">
                    <Alert tone="error">{toApiError(error).title}</Alert>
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
                        title="The sessions could not be loaded."
                        action={
                            <button type="button" onClick={() => refetch()} className="font-semibold underline">
                                Try again
                            </button>
                        }
                    />
                </div>
            )}

            {data && data.length === 0 && (
                <p className="px-6 py-10 text-center text-slate-500">This user has no active sessions.</p>
            )}

            {data && data.length > 0 && (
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
                        {data.map((session) => (
                            <Tr key={session.id}>
                                <Td>
                                    <p className="font-semibold">{describeUserAgent(session.userAgent)}</p>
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
                                    <Button
                                        variant="secondary"
                                        size="sm"
                                        loading={revoking && originalArgs?.sessionId === session.id}
                                        onClick={() => revoke({ userId, sessionId: session.id })}
                                    >
                                        Revoke
                                    </Button>
                                </Td>
                            </Tr>
                        ))}
                    </tbody>
                </Table>
            )}
        </Panel>
    );
}