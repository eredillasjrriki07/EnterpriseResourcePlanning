import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { RequirePermission } from './RequirePermission';

vi.mock('@/lib/hooks/usePermissions', () => ({ usePermissions: vi.fn() }));

function mockPermissions(state: { isLoading?: boolean; isError?: boolean; granted?: string[]; refetch?: () => void }) {
    vi.mocked(usePermissions).mockReturnValue({
        me: undefined,
        isLoading: state.isLoading ?? false,
        isError: state.isError ?? false,
        refetch: state.refetch ?? vi.fn(),
        can: (code: string) => (state.granted ?? []).includes(code),
    } as unknown as ReturnType<typeof usePermissions>);
}

function renderGuarded() {
    render(
        <RequirePermission permission="identity.users.view">
            <p>The secret page</p>
        </RequirePermission>,
    );
}

describe('RequirePermission', () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it('shows the page to someone who holds the permission', () => {
        mockPermissions({ granted: ['identity.users.view'] });
        renderGuarded();

        expect(screen.getByText('The secret page')).toBeInTheDocument();
    });

    it('shows a message instead of the page to someone who does not', () => {
        mockPermissions({ granted: ['identity.roles.view'] });
        renderGuarded();

        expect(screen.getByText("You don't have access to this page")).toBeInTheDocument();
        expect(screen.queryByText('The secret page')).not.toBeInTheDocument();
    });

    it('shows neither the page nor the refusal while the permissions load', () => {
        mockPermissions({ isLoading: true });
        renderGuarded();

        expect(screen.queryByText('The secret page')).not.toBeInTheDocument();
        expect(screen.queryByText("You don't have access to this page")).not.toBeInTheDocument();
    });

    it('offers a new try when the permissions could not be loaded', async () => {
        const refetch = vi.fn();

        mockPermissions({ isError: true, refetch });
        renderGuarded();

        await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

        expect(screen.getByText('Your access could not be loaded.')).toBeInTheDocument();
        expect(refetch).toHaveBeenCalledTimes(1);
    });
});