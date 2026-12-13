import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { LoginForm } from './LoginForm';

const { login } = vi.hoisted(() => ({ login: vi.fn() }));

vi.mock('@/lib/api/authApi', () => ({
    useLoginMutation: () => [login, { isLoading: false }],
}));

async function signIn() {
    const user = userEvent.setup();

    render(<LoginForm />);

    await user.type(screen.getByLabelText('Email'), '  ana@example.com ');
    await user.type(screen.getByLabelText('Password'), 'a long passphrase 1');
    await user.click(screen.getByRole('button', { name: 'Sign in' }));
}

describe('LoginForm', () => {
    beforeEach(() => {
        login.mockReset();
    });

    it('sends the trimmed email and the password', async () => {
        login.mockReturnValue({ unwrap: () => Promise.resolve({}) });

        await signIn();

        expect(login).toHaveBeenCalledWith({ email: 'ana@example.com', password: 'a long passphrase 1' });
    });

    it('shows one message for a refused sign-in', async () => {
        login.mockReturnValue({ unwrap: () => Promise.reject({ status: 401, data: { code: 'auth.invalid_credentials' } }) });

        await signIn();

        expect(await screen.findByText('Invalid email or password.')).toBeInTheDocument();
    });

    it('explains a rate limit', async () => {
        login.mockReturnValue({ unwrap: () => Promise.reject({ status: 429, data: { code: 'rate_limit.exceeded' } }) });

        await signIn();

        expect(await screen.findByText('Too many attempts. Wait a minute and try again.')).toBeInTheDocument();
    });

    it('shows the message of any other failure', async () => {
        login.mockReturnValue({
            unwrap: () => Promise.reject({ status: 500, data: { code: 'x', title: 'The server had a problem.' } }),
        });

        await signIn();

        expect(await screen.findByText('The server had a problem.')).toBeInTheDocument();
    });

    it('links to the reset page', () => {
        render(<LoginForm />);

        expect(screen.getByRole('link', { name: 'Forgot password?' })).toHaveAttribute('href', '/forgot-password');
    });
});