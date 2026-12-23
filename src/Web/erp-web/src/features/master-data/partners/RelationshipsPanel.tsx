'use client';

import Link from 'next/link';
import { useState } from 'react';
import type {
    PartnerDetails,
    PartnerListItem,
    PartnerRelationship,
    PartyType,
    RelationshipType,
} from '@/lib/api/masterDataTypes';
import {
    useChangeRelationshipValidityMutation,
    useCreateRelationshipMutation,
    useRemoveRelationshipMutation,
} from '@/lib/api/partnersApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { FormDialog } from '@/components/ui/FormDialog';
import { Select } from '@/components/ui/Select';
import { CollectionPanel } from '../shared/CollectionPanel';
import { FormError } from '../shared/FormError';
import { PeriodFields } from '../shared/PeriodFields';
import { formatPeriod } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';
import { PartnerPicker } from './PartnerPicker';

// A relationship has a direction. This is how each side reads it, seen from the partner of the page.
interface Choice {
    key: string;
    type: RelationshipType;
    pageIsFrom: boolean;
    text: string;
    page?: PartyType; // what the partner of the page must be
    other?: PartyType; // what the other partner must be
}

export const relationshipChoices: Choice[] = [
    { key: 'contactOf', type: 'ContactFor', pageIsFrom: true, text: 'Is a contact person of', page: 'Person', other: 'Organization' },
    { key: 'hasContact', type: 'ContactFor', pageIsFrom: false, text: 'Has the contact person', page: 'Organization', other: 'Person' },
    { key: 'childOf', type: 'ParentOrganization', pageIsFrom: true, text: 'Belongs to the parent', page: 'Organization', other: 'Organization' },
    { key: 'parentOf', type: 'ParentOrganization', pageIsFrom: false, text: 'Is the parent of', page: 'Organization', other: 'Organization' },
    { key: 'billsTo', type: 'BillTo', pageIsFrom: true, text: 'Is billed through' },
    { key: 'billedFor', type: 'BillTo', pageIsFrom: false, text: 'Receives the bills of' },
    { key: 'shipsTo', type: 'ShipTo', pageIsFrom: true, text: 'Is shipped to through' },
    { key: 'shippedFor', type: 'ShipTo', pageIsFrom: false, text: 'Receives the shipments of' },
    { key: 'remitsTo', type: 'RemitTo', pageIsFrom: true, text: 'Is paid through' },
    { key: 'remittedFor', type: 'RemitTo', pageIsFrom: false, text: 'Receives the payments of' },
];

export function describeRelationship(row: PartnerRelationship, pageId: string) {
    const pageIsFrom = row.fromPartyId === pageId;

    return {
        text: relationshipChoices.find((choice) => choice.type === row.type && choice.pageIsFrom === pageIsFrom)?.text ?? row.type,
        otherId: pageIsFrom ? row.toPartyId : row.fromPartyId,
        otherName: pageIsFrom ? row.toPartyName : row.fromPartyName,
    };
}

export function RelationshipsPanel({ partner }: { partner: PartnerDetails }) {
    const { can } = usePermissions();
    const [remove] = useRemoveRelationshipMutation();
    const [adding, setAdding] = useState(false);
    const [editing, setEditing] = useState<PartnerRelationship | null>(null);
    const active = partner.status === 'Active';

    if (!can(P.ContactsView)) return null;

    return (
        <>
            <CollectionPanel
                title="Relationships"
                description="Contact persons, parent organizations and partners that bill, ship or pay for each other."
                rows={partner.relationships}
                empty="No relationships yet."
                nameOf={(row) => `the relationship with ${describeRelationship(row, partner.id).otherName}`}
                addLabel="Add relationship"
                onAdd={active && can(P.ContactsCreate) ? () => setAdding(true) : undefined}
                onEdit={can(P.ContactsUpdate) ? setEditing : undefined}
                onRemove={can(P.ContactsDeactivate) ? (row) => remove(row.id).unwrap() : undefined}
                columns={[
                    {
                        header: 'Relationship',
                        cell: (row) => {
                            const { text, otherId, otherName } = describeRelationship(row, partner.id);

                            return (
                                <>
                                    <span className="block text-slate-500">{text}</span>
                                    <Link
                                        href={`/master-data/business-partners/${otherId}`}
                                        className="font-semibold text-brand-700 hover:underline"
                                    >
                                        {otherName}
                                    </Link>
                                </>
                            );
                        },
                    },
                    { header: 'Valid', cell: (row) => formatPeriod(row.validFrom, row.validTo) },
                ]}
            />

            {adding && <NewRelationshipDialog partner={partner} onClose={() => setAdding(false)} />}
            {editing && <ValidityDialog relationship={editing} onClose={() => setEditing(null)} />}
        </>
    );
}

function NewRelationshipDialog({ partner, onClose }: { partner: PartnerDetails; onClose: () => void }) {
    const [createRelationship] = useCreateRelationshipMutation();
    const { submit, busy, error } = useSubmit();

    const choices = relationshipChoices.filter((choice) => !choice.page || choice.page === partner.partyType);

    const [key, setKey] = useState(choices[0].key);
    const [other, setOther] = useState<PartnerListItem | null>(null);
    const [validFrom, setValidFrom] = useState('');
    const [validTo, setValidTo] = useState('');

    const choice = choices.find((candidate) => candidate.key === key) ?? choices[0];

    async function onSubmit() {
        if (!other) return;

        const saved = await submit(
            () =>
                createRelationship({
                    fromPartyId: choice.pageIsFrom ? partner.id : other.id,
                    toPartyId: choice.pageIsFrom ? other.id : partner.id,
                    type: choice.type,
                    validFrom: validFrom || null,
                    validTo: validTo || null,
                }).unwrap(),
            'Relationship added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title="Add a relationship"
            submitLabel="Add relationship"
            loading={busy}
            disabled={!other}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} />

            <Select
                label={partner.displayName}
                value={key}
                onChange={(e) => {
                    setKey(e.target.value);
                    setOther(null); // the new choice may need another type of partner
                }}
            >
                {choices.map((option) => (
                    <option key={option.key} value={option.key}>
                        {option.text}
                    </option>
                ))}
            </Select>

            <PartnerPicker
                key={key}
                label="Other partner"
                partyType={choice.other}
                excludeId={partner.id}
                value={other}
                onChange={setOther}
            />

            <PeriodFields from={validFrom} to={validTo} onFrom={setValidFrom} onTo={setValidTo} />
        </FormDialog>
    );
}

function ValidityDialog({ relationship, onClose }: { relationship: PartnerRelationship; onClose: () => void }) {
    const [changeValidity] = useChangeRelationshipValidityMutation();
    const reload = useReload('Partner', onClose);
    const { submit, busy, error } = useSubmit();
    const [validFrom, setValidFrom] = useState(relationship.validFrom ?? '');
    const [validTo, setValidTo] = useState(relationship.validTo ?? '');

    async function onSubmit() {
        const saved = await submit(
            () =>
                changeValidity({
                    id: relationship.id,
                    validFrom: validFrom || null,
                    validTo: validTo || null,
                    version: relationship.version,
                }).unwrap(),
            'Saved.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title="Change the period" submitLabel="Save changes" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} onReload={reload} />
            <PeriodFields from={validFrom} to={validTo} onFrom={setValidFrom} onTo={setValidTo} />
        </FormDialog>
    );
}
