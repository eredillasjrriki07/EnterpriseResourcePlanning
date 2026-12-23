import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';
import { toApiError } from '@/lib/api/errors';
import { FormError } from './FormError';

describe('FormError', () => {
    it('offers to reload after a conflict', async () => {
        const onReload = vi.fn();
        const error = toApiError({ status: 409, data: { code: 'masterdata.concurrency_conflict', title: 'Conflict' } });

        render(<FormError error={error} onReload={onReload} />);
        await userEvent.click(screen.getByRole('button', { name: 'Reload' }));

        expect(onReload).toHaveBeenCalledOnce();
    });

    it('lists the messages of fields that do not show their own', () => {
        const error = toApiError({
            status: 400,
            data: { title: 'Invalid', errors: { name: ['Name is too long.'], units: ['Choose a base unit.'] } },
        });

        const { rerender } = render(<FormError error={error} shown={['name']} />);

        expect(screen.getByText('Choose a base unit.')).toBeInTheDocument();
        expect(screen.queryByText('Name is too long.')).not.toBeInTheDocument();

        rerender(<FormError error={error} shown={['name', 'units']} />);
        expect(screen.queryByRole('alert')).not.toBeInTheDocument();
    });
});
