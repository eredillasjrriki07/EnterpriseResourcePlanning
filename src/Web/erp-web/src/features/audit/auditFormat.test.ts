import { describe, expect, it } from 'vitest';
import type { AuditLogItem } from '@/lib/api/types';
import {
    SYSTEM_ACTOR_ID,
    actorLabel,
    buildDetailView,
    outcomeTone,
    parseDetails,
    subjectLabel,
} from './auditFormat';

function entry(overrides: Partial<AuditLogItem> = {}): AuditLogItem {
    return {
        id: 'e1',
        occurredAt: '2026-12-02T13:58:00Z',
        actorId: 'actor-1',
        actorEmail: 'amara@example.com',
        actorName: 'Amara Santos',
        action: 'UserInvited',
        subjectId: '12345678-aaaa-bbbb-cccc-1234567890ab',
        subjectName: 'Marco Dela Cruz',
        outcome: 'Success',
        ipAddress: null,
        userAgent: null,
        correlationId: null,
        detailsJson: null,
        ...overrides,
    };
}

describe('actorLabel', () => {
    it('shows the name, and the email under it', () => {
        expect(actorLabel(entry())).toEqual({ name: 'Amara Santos', email: 'amara@example.com' });
    });

    it('falls back to the email when the name is unknown', () => {
        expect(actorLabel(entry({ actorName: null }))).toEqual({ name: 'amara@example.com', email: null });
    });

    it('shows the system as "System"', () => {
        expect(actorLabel(entry({ actorId: SYSTEM_ACTOR_ID, actorEmail: 'System', actorName: null }))).toEqual({
            name: 'System',
            email: null,
        });
    });

    it('shows a failed sign-in as anonymous, with the account email', () => {
        expect(actorLabel(entry({ action: 'LoginFailed' }))).toEqual({
            name: 'Anonymous',
            email: 'amara@example.com',
        });
    });

    it('shows an entry without an actor as anonymous', () => {
        expect(actorLabel(entry({ actorId: null, actorEmail: null, actorName: null }))).toEqual({
            name: 'Anonymous',
            email: null,
        });
    });
});

describe('subjectLabel', () => {
    it('uses the name of the user it was about', () => {
        expect(subjectLabel(entry(), {})).toBe('Marco Dela Cruz');
    });

    it('uses a short id when the name is unknown', () => {
        expect(subjectLabel(entry({ subjectName: null }), {})).toBe('12345678');
    });

    it('has a dash when there is no subject', () => {
        expect(subjectLabel(entry({ subjectId: null, subjectName: null }), {})).toBe('—');
    });

    it('describes sign-ins in words', () => {
        expect(subjectLabel(entry({ action: 'LoginSucceeded' }), {})).toBe('Sign-in');
        expect(subjectLabel(entry({ action: 'LoginFailed' }), {})).toBe('Sign-in attempt');
    });

    it('uses the path for a denied request', () => {
        expect(subjectLabel(entry({ action: 'AccessDenied' }), { path: '/api/v1/users' })).toBe('/api/v1/users');
    });

    it('writes role events as "Role: name"', () => {
        expect(subjectLabel(entry({ action: 'RoleUpdated', subjectName: 'User Admin' }), {})).toBe('Role: User Admin');
        expect(subjectLabel(entry({ action: 'RoleDeleted', subjectName: null }), {})).toBe('Role: (deleted)');
    });
});

describe('parseDetails', () => {
    it('starts every key with a small letter', () => {
        expect(parseDetails('{"Added":["a"],"displayName":"x"}')).toEqual({ added: ['a'], displayName: 'x' });
    });

    it('returns nothing for empty, broken or unexpected JSON', () => {
        expect(parseDetails(null)).toEqual({});
        expect(parseDetails('{broken')).toEqual({});
        expect(parseDetails('[1,2]')).toEqual({});
    });
});

describe('buildDetailView', () => {
    it('shows added and removed permissions as a diff', () => {
        const details = parseDetails('{"Added":["identity.users.view"],"Removed":["identity.users.unlock"]}');

        expect(buildDetailView('RolePermissionsChanged', details)).toEqual({
            kind: 'diff',
            added: ['identity.users.view'],
            removed: ['identity.users.unlock'],
        });
    });

    it('shows before and after of a changed value', () => {
        const details = parseDetails('{"displayName":{"before":"Ben","after":"Benjamin"}}');

        expect(buildDetailView('UserProfileUpdated', details)).toEqual({
            kind: 'rows',
            rows: [{ label: 'Display name', value: 'Ben → Benjamin' }],
        });
    });

    it('writes empty values and lists in words', () => {
        const details = parseDetails('{"description":{"before":"","after":"New"},"Permissions":["a","b"],"Note":null}');
        const view = buildDetailView('RoleUpdated', details);

        expect(view).toEqual({
            kind: 'rows',
            rows: [
                { label: 'Description', value: '(empty) → New' },
                { label: 'Permissions', value: 'a, b' },
                { label: 'Note', value: '—' },
            ],
        });
    });

    it('has nothing to show without details', () => {
        expect(buildDetailView('LoginSucceeded', {})).toEqual({ kind: 'none' });
    });
});

describe('outcomeTone', () => {
    it('has a color for each outcome', () => {
        expect(outcomeTone('Success')).toBe('green');
        expect(outcomeTone('Failure')).toBe('red');
        expect(outcomeTone('Denied')).toBe('amber');
        expect(outcomeTone('Something else')).toBe('gray');
    });
});