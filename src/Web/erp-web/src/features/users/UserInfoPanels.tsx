import type { ReactNode } from 'react';
import type { UserDetails } from '@/lib/api/types';
import { formatDate, formatDateTime } from '@/lib/format';
import { Panel } from '@/components/ui/Panel';
import { UserStatusBadge } from './UserStatusBadge';

function Row({ label, children }: { label: string; children: ReactNode }) {
    return (
        <div className="flex items-center justify-between gap-4 border-t border-line py-3 first:border-t-0 first:pt-0 last:pb-0">
            <dt className="text-slate-500">{label}</dt>
            <dd className="font-medium">{children}</dd>
        </div>
    );
}

export function AccountPanel({ user }: { user: UserDetails }) {
    return (
        <Panel title="Account">
            <dl className="text-sm">
                <Row label="Status">
                    <UserStatusBadge status={user.status} />
                </Row>
                <Row label="Last sign-in">{formatDateTime(user.lastLoginAt)}</Row>
                <Row label="Invited">{formatDate(user.createdAt)}</Row>
                <Row label="Password change required">{user.mustChangePassword ? 'Yes' : 'No'}</Row>
            </dl>
        </Panel>
    );
}

export function DeactivationPanel() {
    return (
        <Panel title="Deactivation">
            <p className="text-sm text-slate-600">
                A deactivated user cannot sign in and all of their sessions end immediately. You can reactivate
                them later.
            </p>

            <ul className="mt-3 list-disc space-y-1 pl-5 text-sm text-slate-600">
                <li>You cannot deactivate your own account.</li>
                <li>The last active Super Admin cannot be deactivated.</li>
            </ul>
        </Panel>
    );
}