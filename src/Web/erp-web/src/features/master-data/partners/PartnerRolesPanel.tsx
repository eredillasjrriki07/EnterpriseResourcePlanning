'use client';

import { useState } from 'react';
import type { PartnerAddress, PartnerDetails, RoleType } from '@/lib/api/masterDataTypes';
import {
    useChangePartnerRoleMutation,
    useUpdateCustomerProfileMutation,
    useUpdateSupplierProfileMutation,
} from '@/lib/api/partnersApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Button } from '@/components/ui/Button';
import { FormDialog } from '@/components/ui/FormDialog';
import { Panel } from '@/components/ui/Panel';
import { Select } from '@/components/ui/Select';
import { TextField } from '@/components/ui/TextField';
import { ActiveButton } from '../shared/ActiveButton';
import { FormError } from '../shared/FormError';
import { StatusBadge } from '../shared/StatusBadge';
import { orNull } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';

const permissions = {
    Customer: {
        view: P.CustomersView,
        create: P.CustomersCreate,
        update: P.CustomersUpdate,
        deactivate: P.CustomersDeactivate,
        reactivate: P.CustomersReactivate,
    },
    Supplier: {
        view: P.SuppliersView,
        create: P.SuppliersCreate,
        update: P.SuppliersUpdate,
        deactivate: P.SuppliersDeactivate,
        reactivate: P.SuppliersReactivate,
    },
};

function addressText(addresses: PartnerAddress[], id: string | null | undefined): string {
    if (!id) return '—';

    const address = addresses.find((candidate) => candidate.id === id);

    return address ? `${address.line1}, ${address.city}` : 'Set';
}

export function PartnerRolesPanel({ partner }: { partner: PartnerDetails }) {
    const { can } = usePermissions();
    const [changeRole, { isLoading: changing, originalArgs }] = useChangePartnerRoleMutation();
    const { submit, error } = useSubmit();
    const [editing, setEditing] = useState<RoleType | null>(null);

    const active = partner.status === 'Active';

    function change(role: RoleType, next: 'add' | 'deactivate' | 'reactivate') {
        const done = { add: 'added', deactivate: 'deactivated', reactivate: 'reactivated' }[next];

        return submit(
            () => changeRole({ partnerId: partner.id, role, change: next }).unwrap(),
            `${role} role ${done}.`,
        );
    }

    return (
        <Panel title="Roles" description="What this partner is to you.">
            <div className="space-y-6">
                <FormError error={error} />

                {(['Customer', 'Supplier'] as const).map((name) => {
                    const role = partner.roles.find((candidate) => candidate.roleType === name);
                    const allowed = permissions[name];
                    const busy = changing && originalArgs?.role === name;

                    const rows =
                        name === 'Customer'
                            ? [
                                ['Segment', partner.customerProfile?.segment ?? '—'],
                                ['Bill to', addressText(partner.addresses, partner.customerProfile?.defaultBillToAddressId)],
                                ['Ship to', addressText(partner.addresses, partner.customerProfile?.defaultShipToAddressId)],
                            ]
                            : [
                                ['Classification', partner.supplierProfile?.classification ?? '—'],
                                ['Remit to', addressText(partner.addresses, partner.supplierProfile?.defaultRemitToAddressId)],
                                ['Order address', addressText(partner.addresses, partner.supplierProfile?.defaultOrderAddressId)],
                            ];

                    return (
                        <section key={name} aria-label={name} className="border-t border-line pt-6 first-of-type:border-t-0 first-of-type:pt-0">
                            <div className="flex flex-wrap items-center justify-between gap-3">
                                <div className="flex items-center gap-3">
                                    <h3 className="font-semibold">{name}</h3>
                                    {role && <StatusBadge status={role.status} />}
                                </div>

                                {active && (
                                    <div className="flex gap-2">
                                        {!role && can(allowed.create) && (
                                            <Button
                                                variant="secondary"
                                                size="sm"
                                                loading={busy}
                                                aria-label={`Add the ${name} role`}
                                                onClick={() => change(name, 'add')}
                                            >
                                                Add role
                                            </Button>
                                        )}

                                        {role?.status === 'Enabled' && can(allowed.update) && can(allowed.view) && (
                                            <Button
                                                variant="secondary"
                                                size="sm"
                                                aria-label={`Edit the ${name} role`}
                                                onClick={() => setEditing(name)}
                                            >
                                                Edit
                                            </Button>
                                        )}

                                        {role && (
                                            <ActiveButton
                                                name={`the ${name} role`}
                                                size="sm"
                                                active={role.status === 'Enabled'}
                                                canDeactivate={can(allowed.deactivate)}
                                                canReactivate={can(allowed.reactivate)}
                                                busy={busy}
                                                onChange={(next) => change(name, next ? 'reactivate' : 'deactivate')}
                                            >
                                                {partner.displayName} can no longer be chosen as a {name.toLowerCase()}. The
                                                settings of the role are kept.
                                            </ActiveButton>
                                        )}
                                    </div>
                                )}
                            </div>

                            {!role && <p className="mt-2 text-sm text-slate-500">Not a {name.toLowerCase()}.</p>}

                            {role && can(allowed.view) && (
                                <dl className="mt-3 space-y-2 text-sm">
                                    {rows.map(([term, value]) => (
                                        <div key={term} className="flex justify-between gap-4">
                                            <dt className="shrink-0 text-slate-500">{term}</dt>
                                            <dd className="min-w-0 break-words text-right font-medium">{value}</dd>
                                        </div>
                                    ))}
                                </dl>
                            )}
                        </section>
                    );
                })}
            </div>

            {editing && <RoleProfileDialog role={editing} partner={partner} onClose={() => setEditing(null)} />}
        </Panel>
    );
}

interface RoleProfileDialogProps {
    role: RoleType;
    partner: PartnerDetails;
    onClose: () => void;
}

function RoleProfileDialog({ role, partner, onClose }: RoleProfileDialogProps) {
    const { can } = usePermissions();
    const [updateCustomer] = useUpdateCustomerProfileMutation();
    const [updateSupplier] = useUpdateSupplierProfileMutation();
    const reload = useReload('Partner', onClose);
    const { submit, busy, error } = useSubmit();

    const customer = partner.customerProfile;
    const supplier = partner.supplierProfile;
    const isCustomer = role === 'Customer';

    // Both roles have one text and two addresses
    const [text, setText] = useState((isCustomer ? customer?.segment : supplier?.classification) ?? '');
    const [first, setFirst] = useState(
        (isCustomer ? customer?.defaultBillToAddressId : supplier?.defaultRemitToAddressId) ?? '',
    );
    const [second, setSecond] = useState(
        (isCustomer ? customer?.defaultShipToAddressId : supplier?.defaultOrderAddressId) ?? '',
    );

    async function onSubmit() {
        const target = { partnerId: partner.id, version: partner.version };

        const saved = await submit(
            () =>
                isCustomer
                    ? updateCustomer({
                        ...target,
                        segment: orNull(text),
                        defaultBillToAddressId: first || null,
                        defaultShipToAddressId: second || null,
                    }).unwrap()
                    : updateSupplier({
                        ...target,
                        classification: orNull(text),
                        defaultRemitToAddressId: first || null,
                        defaultOrderAddressId: second || null,
                    }).unwrap(),
            'Saved.',
        );

        if (saved) onClose();
    }

    const options = (
        <>
            <option value="">None</option>
            {partner.addresses.map((address) => (
                <option key={address.id} value={address.id}>
                    {address.line1}, {address.city}
                </option>
            ))}
        </>
    );

    return (
        <FormDialog title={`Edit the ${role} role`} submitLabel="Save changes" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} onReload={reload} />

            <TextField label={isCustomer ? 'Segment' : 'Classification'} value={text} onChange={(e) => setText(e.target.value)} />

            {can(P.AddressesView) ? (
                <>
                    <Select
                        label={isCustomer ? 'Default bill-to address' : 'Default remit-to address'}
                        value={first}
                        onChange={(e) => setFirst(e.target.value)}
                    >
                        {options}
                    </Select>
                    <Select
                        label={isCustomer ? 'Default ship-to address' : 'Default order address'}
                        value={second}
                        onChange={(e) => setSecond(e.target.value)}
                    >
                        {options}
                    </Select>
                </>
            ) : (
                <p className="text-sm text-slate-500">
                    The default addresses stay as they are, because you don&apos;t have access to addresses.
                </p>
            )}
        </FormDialog>
    );
}
