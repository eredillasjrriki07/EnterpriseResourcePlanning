'use client';

import Link from 'next/link';
import { useParams, useSearchParams } from 'next/navigation';
import { useState } from 'react';
import { Lock } from 'lucide-react';
import { toApiError, type ApiError } from '@/lib/api/errors';
import {
    useDeactivateUserMutation,
    useGetUserQuery,
    useReactivateUserMutation,
    useResendInvitationMutation,
    useRevokeAllUserSessionsMutation,
    useUnlockUserMutation,
} from '@/lib/api/usersApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { Permissions } from '@/lib/permissions';
import { Breadcrumb } from '@/components/layout/Breadcrumb';
import { Alert } from '@/components/ui/Alert';
import { Avatar } from '@/components/ui/Avatar';
import { Button } from '@/components/ui/Button';
import { ConfirmDialog } from '@/components/ui/ConfirmDialog';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Spinner } from '@/components/ui/Spinner';
import { ProfilePanel } from './ProfilePanel';
import { RoleAssignmentsPanel } from './RoleAssignmentsPanel';
import { AccountPanel, DeactivationPanel } from './UserInfoPanels';
import { UserSessionsPanel } from './UserSessionsPanel';
import { UserStatusBadge } from './UserStatusBadge';
import { useToast } from '@/lib/hooks/useToast';

function formatTime(iso: string): string {
    return new Date(iso).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
}

export function UserDetailView() {
    const { id } = useParams<{ id: string }>();
    const searchParams = useSearchParams();
    const { me, can } = usePermissions();
    const toast = useToast();

    const { data: user, isLoading, isError, error, refetch } = useGetUserQuery(id);

    const [deactivate, { isLoading: deactivating }] = useDeactivateUserMutation();
    const [reactivate, { isLoading: reactivating }] = useReactivateUserMutation();
    const [unlock, { isLoading: unlocking }] = useUnlockUserMutation();
    const [resend, { isLoading: resending }] = useResendInvitationMutation();
    const [revokeAll, { isLoading: revokingAll }] = useRevokeAllUserSessionsMutation();

    const [confirm, setConfirm] = useState<'deactivate' | 'signout' | null>(null);
    const [notice, setNotice] = useState<string | null>(
        searchParams.get('invited') === '1'
            ? 'Invitation sent. The link works once and expires 72 hours after it was sent.'
            : null,
    );
    const [actionError, setActionError] = useState<ApiError | null>(null);

    async function run(action: () => Promise<unknown>, success: string) {
        setNotice(null);
        setActionError(null);

        try {
            await action();
            toast.success(success);
        } catch (err) {
            setActionError(toApiError(err));
        } finally {
            setConfirm(null);
        }
    }

    if (isLoading) {
        return (
            <div className="flex justify-center py-20 text-brand-700">
                <Spinner className="h-7 w-7" />
            </div>
        );
    }

    if (isError || !user) {
        if (toApiError(error).status === 404) {
            return (
                <PlaceholderPanel title="User not found">
                    <Link href="/identity/users" className="font-medium text-brand-700 hover:underline">
                        Back to users
                    </Link>
                </PlaceholderPanel>
            );
        }

        return (
            <Alert
                tone="error"
                title="The user could not be loaded."
                action={
                    <button type="button" onClick={() => refetch()} className="font-semibold underline">
                        Try again
                    </button>
                }
            />
        );
    }

    const isSelf = me?.id === user.id;
    const isLocked = user.status === 'Active' && user.lockedUntil !== null;

    return (
        <>
            <Breadcrumb
                items={[{ label: 'Users', href: '/identity/users' }, { label: user.displayName }]}
            />

            <div className="mb-6 flex flex-wrap items-start justify-between gap-4">
                <div className="flex items-center gap-4">
                    <Avatar name={user.displayName} size="lg" muted={user.status === 'Deactivated'} />

                    <div className="min-w-0">
                        <div className="flex flex-wrap items-center gap-3">
                            <h1 className="text-3xl font-bold tracking-tight">{user.displayName}</h1>
                            <UserStatusBadge status={user.status} />
                        </div>

                        <p className="text-slate-500">{user.email}</p>
                    </div>
                </div>

                <div className="flex flex-wrap gap-3">
                    {user.status === 'Active' && can(Permissions.SessionsRevoke) && (
                        <Button variant="secondary" onClick={() => setConfirm('signout')}>
                            Sign out everywhere
                        </Button>
                    )}

                    {user.status === 'Active' && can(Permissions.UsersDeactivate) && (
                        <Button
                            variant="danger"
                            disabled={isSelf}
                            title={isSelf ? 'You cannot deactivate your own account.' : undefined}
                            onClick={() => setConfirm('deactivate')}
                        >
                            Deactivate
                        </Button>
                    )}

                    {user.status === 'Invited' && can(Permissions.UsersInvite) && (
                        <Button
                            variant="secondary"
                            loading={resending}
                            onClick={() =>
                                run(() => resend(user.id).unwrap(), 'A new invitation was sent. The previous link no longer works.')
                            }
                        >
                            Resend invitation
                        </Button>
                    )}

                    {user.status === 'Deactivated' && can(Permissions.UsersDeactivate) && (
                        <Button
                            variant="secondary"
                            loading={reactivating}
                            onClick={() => run(() => reactivate(user.id).unwrap(), 'The user was reactivated.')}
                        >
                            Reactivate
                        </Button>
                    )}
                </div>
            </div>

            <div className="space-y-4">
                {notice && <Alert tone="success">{notice}</Alert>}
                {actionError && <Alert tone="error">{actionError.title}</Alert>}

                {isLocked && user.lockedUntil && (
                    <Alert
                        tone="error"
                        icon={<Lock className="h-5 w-5" aria-hidden="true" />}
                        title="This account is locked"
                        action={
                            can(Permissions.UsersUnlock) && (
                                <Button
                                    variant="danger"
                                    loading={unlocking}
                                    onClick={() => run(() => unlock(user.id).unwrap(), 'The account was unlocked.')}
                                >
                                    Unlock account
                                </Button>
                            )
                        }
                    >
                        Five failed sign-ins. It unlocks automatically at {formatTime(user.lockedUntil)}, or you can
                        unlock it now.
                    </Alert>
                )}
            </div>

            <div className="mt-6 grid items-start gap-6 xl:grid-cols-[3fr_2fr]">
                <div className="space-y-6">
                    <ProfilePanel
                        key={user.version}
                        user={user}
                        canEdit={can(Permissions.UsersEdit)}
                        onReload={() => refetch()}
                    />

                    <RoleAssignmentsPanel user={user} canManage={can(Permissions.RoleAssignmentsManage)} />
                </div>

                <div className="space-y-6">
                    <AccountPanel user={user} />
                    <DeactivationPanel />
                </div>
            </div>

            {can(Permissions.SessionsRevoke) && (
                <div className="mt-6">
                    <UserSessionsPanel userId={user.id} />
                </div>
            )}

            <ConfirmDialog
                open={confirm === 'deactivate'}
                title={`Deactivate ${user.displayName}?`}
                confirmLabel="Deactivate"
                tone="danger"
                loading={deactivating}
                onConfirm={() =>
                    run(() => deactivate(user.id).unwrap(), 'The user was deactivated. All of their sessions ended.')
                }
                onCancel={() => setConfirm(null)}
            >
                They will be signed out immediately and cannot sign in until you reactivate them.
            </ConfirmDialog>

            <ConfirmDialog
                open={confirm === 'signout'}
                title={`Sign ${user.displayName} out everywhere?`}
                confirmLabel="Sign out everywhere"
                tone="danger"
                loading={revokingAll}
                onConfirm={() =>
                    run(() => revokeAll(user.id).unwrap(), 'All sessions of this user were ended.')
                }
                onCancel={() => setConfirm(null)}
            >
                Every device of this user is signed out at once. They can sign in again with their password.
            </ConfirmDialog>
        </>
    );
}