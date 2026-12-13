import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import type { ComponentProps } from 'react';
import { describe, expect, it, vi } from 'vitest';
import type { PermissionInfo } from '@/lib/api/types';
import { PermissionPicker } from './PermissionPicker';

const catalog: PermissionInfo[] = [
    { code: 'identity.users.view', description: 'See the list of users', isObsolete: false },
    { code: 'identity.users.invite', description: 'Invite new users', isObsolete: false },
    { code: 'identity.roles.view', description: 'See the roles', isObsolete: false },
];

function setup(overrides: Partial<ComponentProps<typeof PermissionPicker>> = {}) {
    const onToggle = vi.fn();

    render(
        <PermissionPicker
            permissions={catalog}
            selected={new Set(['identity.users.view'])}
            held={new Set(['identity.users.view', 'identity.users.invite'])}
            readOnly={false}
            onToggle={onToggle}
            {...overrides}
        />,
    );

    return { onToggle, user: userEvent.setup() };
}

const box = (description: string) => screen.getByRole('checkbox', { name: new RegExp(description) });

describe('PermissionPicker', () => {
    it('groups the permissions by module and resource', () => {
        setup();

        expect(screen.getByText('identity.users')).toBeInTheDocument();
        expect(screen.getByText('identity.roles')).toBeInTheDocument();
    });

    it('shows what the role has as ticked', () => {
        setup();

        expect(box('See the list of users')).toBeChecked();
        expect(box('Invite new users')).not.toBeChecked();
    });

    it('lets the person tick a permission they hold', async () => {
        const { onToggle, user } = setup();

        await user.click(box('Invite new users'));

        expect(onToggle).toHaveBeenCalledWith('identity.users.invite');
    });

    it('does not let the person tick a permission they do not hold', () => {
        setup();

        expect(box('See the roles')).toBeDisabled();
    });

    it('lets the person untick a permission they do not hold (taking one away is allowed)', () => {
        setup({ held: new Set() });

        expect(box('See the list of users')).toBeEnabled();
        expect(box('Invite new users')).toBeDisabled();
    });

    it('disables everything when it is read-only', () => {
        setup({ readOnly: true });

        for (const checkbox of screen.getAllByRole('checkbox')) {
            expect(checkbox).toBeDisabled();
        }
    });
});