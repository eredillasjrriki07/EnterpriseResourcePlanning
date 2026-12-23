import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { NewPartnerView } from './NewPartnerView';

const { create, push, granted } = vi.hoisted(() => ({
    create: vi.fn(),
    push: vi.fn(),
    granted: { codes: [] as string[] },
}));

vi.mock('@/lib/api/partnersApi', () => ({ useCreatePartnerMutation: () => [create] }));
vi.mock('@/lib/hooks/useToast', () => ({ useToast: () => ({ success: vi.fn(), error: vi.fn() }) }));
vi.mock('@/lib/hooks/usePermissions', () => ({
    usePermissions: () => ({ can: (code: string) => granted.codes.includes(code) }),
}));
vi.mock('next/navigation', () => ({
    useRouter: () => ({ push }),
    useSearchParams: () => new URLSearchParams('role=Customer'),
}));

const answer = (body: object) => ({ unwrap: () => Promise.resolve(body) });

describe('NewPartnerView', () => {
    beforeEach(() => {
        vi.clearAllMocks();
        granted.codes = [P.CustomersCreate];
    });

    it('offers only the roles the person may give, and starts with the one in the address', () => {
        render(<NewPartnerView />);

        expect(screen.getByRole('checkbox', { name: /Customer/ })).toBeChecked();
        expect(screen.queryByRole('checkbox', { name: /Supplier/ })).not.toBeInTheDocument();
    });

    it('asks for a reason when similar partners exist, and sends it with the second try', async () => {
        const user = userEvent.setup();
        const match = { id: 'p1', partnerCode: 'BP-1', displayName: 'Acme Inc', score: 90, matchedOn: ['name'] };

        create.mockReturnValueOnce(answer({ partnerId: null, partnerCode: null, possibleDuplicates: [match] }));
        create.mockReturnValueOnce(answer({ partnerId: 'p2', partnerCode: 'BP-2', possibleDuplicates: [] }));

        render(<NewPartnerView />);
        await user.type(screen.getByLabelText('Legal name'), ' Acme Inc ');
        await user.click(screen.getByRole('button', { name: 'Create partner' }));

        expect(await screen.findByText('This partner may already exist')).toBeInTheDocument();
        expect(push).not.toHaveBeenCalled();

        await user.type(screen.getByLabelText('Why is this a different partner?'), 'Another branch');
        await user.click(screen.getByRole('button', { name: 'Create anyway' }));

        expect(create).toHaveBeenLastCalledWith(
            expect.objectContaining({
                legalName: 'Acme Inc',
                roles: ['Customer'],
                duplicateOverrideReason: 'Another branch',
            }),
        );
        expect(push).toHaveBeenCalledWith('/master-data/business-partners/p2');
    });
});
