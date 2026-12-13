import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ForgotPasswordCard } from './ForgotPasswordCard';

const { trigger } = vi.hoisted(() => ({ trigger: vi.fn() }));

vi.mock('@/lib/api/authApi', () => ({
    useForgotPasswordMutation: () => [trigger, { isLoading: false }],
}));

async function submit(email: string) {
    const user = userEvent.setup();

    render(<ForgotPasswordCard />);

    await user.type(screen.getByLabelText('Email'), email);
    await user.click(screen.getByRole('button', { name: 'Send reset link' }));
}

describe('ForgotPasswordCard', () => {
    beforeEach(() => {
        trigger.mockReset();
    });

    it('sends the trimmed address and shows the same message whatever the answer', async () => {
        trigger.mockReturnValue({ unwrap: () => Promise.resolve() });

        await submit('  ana@example.com ');

        expect(trigger).toHaveBeenCalledWith({ email: 'ana@example.com' });
        expect(await screen.findByText('Check your email')).toBeInTheDocument();
        expect(screen.getByText(/only the newest link works/)).toBeInTheDocument();
    });

    it('explains a rate limit', async () => {
        trigger.mockReturnValue({ unwrap: () => Promise.reject({ status: 429, data: { code: 'rate_limit.exceeded' } }) });

        await submit('ana@example.com');

        expect(await screen.findByText('Too many reset requests for this address. Try again later.')).toBeInTheDocument();
    });

    it('shows the message of any other failure', async () => {
        trigger.mockReturnValue({
            unwrap: () => Promise.reject({ status: 500, data: { code: 'x', title: 'The server had a problem.' } }),
        });

        await submit('ana@example.com');

        expect(await screen.findByText('The server had a problem.')).toBeInTheDocument();
    });
});