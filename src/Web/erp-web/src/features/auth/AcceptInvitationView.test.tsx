import { render, screen } from '@testing-library/react';
import { useSearchParams } from 'next/navigation';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { useCheckLinkQuery } from '@/lib/api/linksApi';
import { AcceptInvitationView } from './AcceptInvitationView';

vi.mock('next/navigation', () => ({ useSearchParams: vi.fn() }));
vi.mock('@/lib/api/linksApi', () => ({ useCheckLinkQuery: vi.fn() }));
vi.mock('@/lib/api/authApi', () => ({ useAcceptInvitationMutation: () => [vi.fn(), {}] }));

function arrange(query: string, check: Record<string, unknown> = {}) {
    vi.mocked(useSearchParams).mockReturnValue(
        new URLSearchParams(query) as unknown as ReturnType<typeof useSearchParams>,
    );
    vi.mocked(useCheckLinkQuery).mockReturnValue({ isLoading: false, isError: false, ...check } as never);

    return render(<AcceptInvitationView />);
}

describe('AcceptInvitationView', () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it('says so when the link has no token, and does not ask the API', () => {
        arrange('');

        expect(screen.getByText('This link is incomplete')).toBeInTheDocument();
        expect(useCheckLinkQuery).toHaveBeenCalledWith(
            { purpose: 'invitation', token: '' },
            expect.objectContaining({ skip: true }),
        );
    });

    it('shows that it is checking the link', () => {
        arrange('token=abc', { isLoading: true });

        expect(screen.getByText('Checking your link…')).toBeInTheDocument();
        expect(screen.queryByLabelText('New password')).not.toBeInTheDocument();
    });

    it('tells at once that the link is no longer valid, without any password field', () => {
        arrange('token=abc', {
            isError: true,
            error: { status: 400, data: { code: 'auth.invalid_link', title: 'Invalid link' } },
        });

        expect(screen.getByText('This invitation link is no longer valid')).toBeInTheDocument();
        expect(screen.queryByLabelText('New password')).not.toBeInTheDocument();
    });

    it('shows the form, and the invited email, when the link is good', () => {
        arrange('token=abc&email=ana%40example.com');

        expect(screen.getByText('Welcome. Set your password.')).toBeInTheDocument();
        expect(screen.getByLabelText('Email')).toHaveValue('ana@example.com');
    });

    it('still shows the form when the check itself failed (a network problem says nothing about the link)', () => {
        arrange('token=abc', { isError: true, error: { status: 'FETCH_ERROR', error: 'Failed to fetch' } });

        expect(screen.getByText('Welcome. Set your password.')).toBeInTheDocument();
    });
});