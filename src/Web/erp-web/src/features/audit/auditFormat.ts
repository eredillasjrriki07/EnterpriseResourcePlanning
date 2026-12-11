import type { AuditLogItem } from '@/lib/api/types';

// The id the API uses for "the system itself" (locking an account, for example)
export const SYSTEM_ACTOR_ID = '00000000-0000-0000-0000-000000000001';

// Every kind of event the Identity module writes
export const auditActions = [
    'AccessDenied',
    'AccountLocked',
    'InvitationResent',
    'LoginFailed',
    'LoginSucceeded',
    'PasswordChanged',
    'PasswordResetRequested',
    'RefreshTokenReuseDetected',
    'RoleAssigned',
    'RoleCreated',
    'RoleDeleted',
    'RolePermissionsChanged',
    'RoleRevoked',
    'RoleUpdated',
    'SessionRevoked',
    'UserActivated',
    'UserDeactivated',
    'UserInvited',
    'UserProfileUpdated',
    'UserReactivated',
    'UserUnlocked',
] as const;

const roleActions = new Set(['RoleCreated', 'RoleUpdated', 'RoleDeleted', 'RolePermissionsChanged']);

export function shortId(id: string | null): string {
    return id ? id.slice(0, 8) : '—';
}

export function outcomeTone(outcome: string): 'green' | 'red' | 'amber' | 'gray' {
    switch (outcome) {
        case 'Success':
            return 'green';
        case 'Failure':
            return 'red';
        case 'Denied':
            return 'amber';
        default:
            return 'gray';
    }
}

// "2 Dec 2026, 13:58"
export function formatFullDateTime(iso: string): string {
    return new Date(iso).toLocaleString('en-GB', {
        day: 'numeric',
        month: 'short',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
    });
}

export interface ActorLabel {
    name: string;
    email: string | null;
}

export function actorLabel(entry: AuditLogItem): ActorLabel {
    if (entry.actorId === SYSTEM_ACTOR_ID) {
        return { name: 'System', email: null };
    }

    // A failed sign-in is not an action of a signed-in person, even when we know whose account it was
    if (entry.action === 'LoginFailed' || entry.actorId === null) {
        return { name: 'Anonymous', email: entry.actorEmail };
    }

    return {
        name: entry.actorName ?? entry.actorEmail ?? shortId(entry.actorId),
        email: entry.actorName ? entry.actorEmail : null,
    };
}

// The details are stored as JSON with mixed capital letters ("Added" and "displayName"),
// so every key is normalized to start with a small letter.
export function parseDetails(json: string | null): Record<string, unknown> {
    if (!json) return {};

    try {
        const value: unknown = JSON.parse(json);

        if (typeof value !== 'object' || value === null || Array.isArray(value)) return {};

        return Object.fromEntries(
            Object.entries(value).map(([key, item]) => [key.charAt(0).toLowerCase() + key.slice(1), item]),
        );
    } catch {
        return {};
    }
}

export function subjectLabel(entry: AuditLogItem, details: Record<string, unknown>): string {
    switch (entry.action) {
        case 'LoginSucceeded':
            return 'Sign-in';
        case 'LoginFailed':
            return 'Sign-in attempt';
        case 'AccessDenied':
            return typeof details.path === 'string' ? details.path : '—';
    }

    if (roleActions.has(entry.action)) {
        const name = entry.subjectName ?? (entry.action === 'RoleDeleted' ? '(deleted)' : shortId(entry.subjectId));

        return `Role: ${name}`;
    }

    if (!entry.subjectId) return '—';

    return entry.subjectName ?? shortId(entry.subjectId);
}

export type DetailView =
    | { kind: 'diff'; added: string[]; removed: string[] }
    | { kind: 'rows'; rows: { label: string; value: string }[] }
    | { kind: 'none' };

function asStrings(value: unknown): string[] {
    return Array.isArray(value) ? value.filter((item): item is string => typeof item === 'string') : [];
}

// "scopeType" becomes "Scope type"
function humanize(key: string): string {
    const spaced = key.replace(/([a-z0-9])([A-Z])/g, '$1 $2').toLowerCase();

    return spaced.charAt(0).toUpperCase() + spaced.slice(1);
}

function formatValue(value: unknown): string {
    if (value === null || value === undefined) return '—';
    if (typeof value === 'string') return value === '' ? '(empty)' : value;
    if (typeof value === 'number' || typeof value === 'boolean') return String(value);
    if (Array.isArray(value)) return value.map(formatValue).join(', ') || '—';

    if (typeof value === 'object') {
        const record = value as Record<string, unknown>;

        // { before, after }: a change of one value
        if ('before' in record && 'after' in record) {
            return `${formatValue(record.before)} → ${formatValue(record.after)}`;
        }

        return JSON.stringify(value);
    }

    return String(value);
}

export function buildDetailView(action: string, details: Record<string, unknown>): DetailView {
    if (action === 'RolePermissionsChanged') {
        return { kind: 'diff', added: asStrings(details.added), removed: asStrings(details.removed) };
    }

    const rows = Object.entries(details).map(([key, value]) => ({
        label: humanize(key),
        value: formatValue(value),
    }));

    return rows.length > 0 ? { kind: 'rows', rows } : { kind: 'none' };
}