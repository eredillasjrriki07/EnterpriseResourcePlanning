'use client';

import { useState } from 'react';
import type { PartnerAddress, PartnerContactPoint, PartnerDetails, PartnerIdentifier } from '@/lib/api/masterDataTypes';
import { useRemovePartnerPartMutation } from '@/lib/api/partnersApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Badge } from '@/components/ui/Badge';
import { CollectionPanel } from '../shared/CollectionPanel';
import { formatPeriod, label } from '../shared/text';
import { AddressDialog, ContactPointDialog, IdentifierDialog } from './PartnerPartDialogs';

export function AddressesPanel({ partner }: { partner: PartnerDetails }) {
    const { can } = usePermissions();
    const [remove] = useRemovePartnerPartMutation();
    const [open, setOpen] = useState<PartnerAddress | 'new' | null>(null);
    const active = partner.status === 'Active';

    if (!can(P.AddressesView)) return null;

    return (
        <>
            <CollectionPanel
                title="Addresses"
                rows={partner.addresses}
                empty="No addresses yet."
                nameOf={(address) => `the address ${address.line1}`}
                addLabel="Add address"
                onAdd={active && can(P.AddressesCreate) ? () => setOpen('new') : undefined}
                onEdit={active && can(P.AddressesUpdate) ? setOpen : undefined}
                onRemove={
                    active && can(P.AddressesDeactivate)
                        ? (address) => remove({ partnerId: partner.id, part: 'addresses', id: address.id }).unwrap()
                        : undefined
                }
                columns={[
                    {
                        header: 'Address',
                        cell: (address) => (
                            <>
                                {address.addressee && <span className="block font-semibold">{address.addressee}</span>}
                                {[address.line1, address.line2, address.line3].filter(Boolean).join(', ')}
                                <span className="block text-slate-500">
                                    {[address.postalCode, address.city, address.adminArea, address.countryCode]
                                        .filter(Boolean)
                                        .join(', ')}
                                </span>
                                {address.deliveryInstructions && (
                                    <span className="block text-slate-500">{address.deliveryInstructions}</span>
                                )}
                            </>
                        ),
                    },
                    {
                        header: 'Type',
                        cell: (address) => (
                            <span className="flex flex-wrap items-center gap-2">
                                {label(address.type)}
                                {address.isDefault && <Badge tone="blue">Default</Badge>}
                            </span>
                        ),
                    },
                    { header: 'Valid', cell: (address) => formatPeriod(address.validFrom, address.validTo) },
                ]}
            />

            {open && <AddressDialog partner={partner} value={open === 'new' ? null : open} onClose={() => setOpen(null)} />}
        </>
    );
}

export function ContactPointsPanel({ partner }: { partner: PartnerDetails }) {
    const { can } = usePermissions();
    const [remove] = useRemovePartnerPartMutation();
    const [open, setOpen] = useState<PartnerContactPoint | 'new' | null>(null);
    const active = partner.status === 'Active';

    if (!can(P.ContactsView)) return null;

    return (
        <>
            <CollectionPanel
                title="Contacts"
                rows={partner.contactPoints}
                empty="No email addresses, phone numbers or websites yet."
                nameOf={(contact) => contact.value}
                addLabel="Add contact"
                onAdd={active && can(P.ContactsCreate) ? () => setOpen('new') : undefined}
                onEdit={active && can(P.ContactsUpdate) ? setOpen : undefined}
                onRemove={
                    active && can(P.ContactsDeactivate)
                        ? (contact) => remove({ partnerId: partner.id, part: 'contacts', id: contact.id }).unwrap()
                        : undefined
                }
                columns={[
                    {
                        header: 'Contact',
                        cell: (contact) => (
                            <>
                                <span className="break-all font-semibold">{contact.value}</span>
                                <span className="block text-slate-500">{contact.type}</span>
                            </>
                        ),
                    },
                    {
                        header: 'Used for',
                        cell: (contact) => (
                            <span className="flex flex-wrap items-center gap-2">
                                {contact.usage}
                                {contact.isPreferred && <Badge tone="blue">Preferred</Badge>}
                            </span>
                        ),
                    },
                    { header: 'Valid', cell: (contact) => formatPeriod(contact.validFrom, contact.validTo) },
                ]}
            />

            {open && (
                <ContactPointDialog partner={partner} value={open === 'new' ? null : open} onClose={() => setOpen(null)} />
            )}
        </>
    );
}

export function IdentifiersPanel({ partner }: { partner: PartnerDetails }) {
    const { can } = usePermissions();
    const [remove] = useRemovePartnerPartMutation();
    const [open, setOpen] = useState<PartnerIdentifier | 'new' | null>(null);
    const canEdit = partner.status === 'Active' && can(P.BusinessPartnersUpdate);

    return (
        <>
            <CollectionPanel
                title="Identifiers"
                description="Tax, VAT and registration numbers."
                rows={partner.identifiers}
                empty="No identifiers yet."
                nameOf={(identifier) => `the ${label(identifier.type)} number`}
                addLabel="Add identifier"
                onAdd={canEdit ? () => setOpen('new') : undefined}
                onEdit={canEdit ? setOpen : undefined}
                onRemove={
                    canEdit
                        ? (identifier) => remove({ partnerId: partner.id, part: 'identifiers', id: identifier.id }).unwrap()
                        : undefined
                }
                columns={[
                    { header: 'Type', cell: (identifier) => `${label(identifier.type)} (${identifier.issuingCountry})` },
                    { header: 'Number', cell: (identifier) => <span className="font-mono text-xs">{identifier.value}</span> },
                    { header: 'Valid', cell: (identifier) => formatPeriod(identifier.validFrom, identifier.validTo) },
                ]}
            />

            {open && <IdentifierDialog partner={partner} value={open === 'new' ? null : open} onClose={() => setOpen(null)} />}
        </>
    );
}
