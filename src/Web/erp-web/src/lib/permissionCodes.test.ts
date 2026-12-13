import { describe, expect, it } from 'vitest';
import type { PermissionInfo } from './api/types';
import { actionLabel, groupKey, groupPermissions, moduleOf } from './permissionCodes';

const info = (code: string): PermissionInfo => ({ code, description: '', isObsolete: false });

describe('permission codes', () => {
    it('finds the group and the module', () => {
        expect(groupKey('identity.users.view')).toBe('identity.users');
        expect(moduleOf('identity.users.view')).toBe('identity');
    });

    it('turns the last part into a label', () => {
        expect(actionLabel('identity.users.view')).toBe('View');
        expect(actionLabel('identity.role-assignments.manage')).toBe('Manage');
        expect(actionLabel('identity.users.reset-mfa')).toBe('Reset mfa');
    });
});

describe('groupPermissions', () => {
    const input = [
        info('identity.users.invite'),
        info('identity.roles.view'),
        info('identity.users.view'),
        info('identity.users.edit'),
    ];

    it('sorts the groups, and puts View first inside a group', () => {
        const groups = groupPermissions(input);

        expect(groups.map((group) => group.key)).toEqual(['identity.roles', 'identity.users']);
        expect(groups[1].items.map((item) => item.code)).toEqual([
            'identity.users.view',
            'identity.users.edit',
            'identity.users.invite',
        ]);
    });

    it('does not change the list it was given', () => {
        const before = input.map((item) => item.code);

        groupPermissions(input);

        expect(input.map((item) => item.code)).toEqual(before);
    });
});