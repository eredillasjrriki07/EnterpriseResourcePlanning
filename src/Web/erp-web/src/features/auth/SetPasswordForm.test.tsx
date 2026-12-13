import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import type { ComponentProps } from 'react';
import { describe, expect, it, vi } from 'vitest';
import { SetPasswordForm } from './SetPasswordForm';

function setup(overrides: Partial<ComponentProps<typeof SetPasswordForm>> = {}) {
    const props: ComponentProps<typeof SetPasswordForm> = {
        title: 'Welcome. Set your password.',
        intro: 'Choose a password.',
        submitLabel: 'Set password',
        footnote: 'This link works once.',
        passwordField: 'password',
        linkProblem: 'This link is no longer valid.',
        submit: vi.fn().mockResolvedValue(undefined),
        onDone: vi.fn(),
        ...overrides,
    };

    render(<SetPasswordForm {...props} />);

    return { props, user: userEvent.setup() };
}

async function fillAndSubmit(user: ReturnType<typeof userEvent.setup>, password: string, confirm = password) {
    await user.type(screen.getByLabelText('New password'), password);
    await user.type(screen.getByLabelText('Confirm password'), confirm);
    await user.click(screen.getByRole('button', { name: 'Set password' }));
}

describe('SetPasswordForm', () => {
    it('sends nothing when the two passwords differ', async () => {
        const { props, user } = setup();

        await fillAndSubmit(user, 'a long passphrase 1', 'a different one 2');

        expect(await screen.findByText('The passwords do not match.')).toBeInTheDocument();
        expect(props.submit).not.toHaveBeenCalled();
    });

    it('sends the password and reports success', async () => {
        const { props, user } = setup();

        await fillAndSubmit(user, 'a long passphrase 1');

        expect(props.submit).toHaveBeenCalledWith('a long passphrase 1');
        expect(props.onDone).toHaveBeenCalledTimes(1);
    });

    it('shows the message of the API under the password field', async () => {
        const { props, user } = setup({
            submit: vi.fn().mockRejectedValue({
                status: 400,
                data: { code: 'validation.failed', title: 'Invalid', errors: { password: ['That password is too common.'] } },
            }),
        });

        await fillAndSubmit(user, 'password1234');

        expect(await screen.findByText('That password is too common.')).toBeInTheDocument();
        expect(props.onDone).not.toHaveBeenCalled();
    });

    it('explains a link that is no longer valid', async () => {
        const { user } = setup({
            submit: vi.fn().mockRejectedValue({ status: 400, data: { code: 'auth.invalid_link', title: 'Invalid link' } }),
        });

        await fillAndSubmit(user, 'a long passphrase 1');

        expect(await screen.findByText('This link is no longer valid.')).toBeInTheDocument();
    });

    it('shows any other failure as a general message', async () => {
        const { user } = setup({
            submit: vi.fn().mockRejectedValue({ status: 500, data: { code: 'x', title: 'The server had a problem.' } }),
        });

        await fillAndSubmit(user, 'a long passphrase 1');

        expect(await screen.findByText('The server had a problem.')).toBeInTheDocument();
    });

    it('shows the email read-only when it is known', () => {
        setup({ email: 'ana@example.com' });

        const field = screen.getByLabelText('Email');

        expect(field).toHaveValue('ana@example.com');
        expect(field).toHaveAttribute('readonly');
    });
}); 