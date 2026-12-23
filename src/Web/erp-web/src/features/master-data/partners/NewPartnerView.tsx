'use client';

import Link from 'next/link';
import { useRouter, useSearchParams } from 'next/navigation';
import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import type { CreatePartnerResponse, DuplicateMatch, PartyType, RoleType } from '@/lib/api/masterDataTypes';
import { useCreatePartnerMutation } from '@/lib/api/partnersApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { useToast } from '@/lib/hooks/useToast';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Alert } from '@/components/ui/Alert';
import { Button, ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Checkbox } from '@/components/ui/Checkbox';
import { Select } from '@/components/ui/Select';
import { TextArea } from '@/components/ui/TextArea';
import { TextField } from '@/components/ui/TextField';
import { FormError } from '../shared/FormError';
import { orNull } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';

const roleChoices: { role: RoleType; permission: string; hint: string }[] = [
    { role: 'Customer', permission: P.CustomersCreate, hint: 'You sell to them.' },
    { role: 'Supplier', permission: P.SuppliersCreate, hint: 'You buy from them.' },
];

// What the API calls the things two partners have in common
const matchNames: Record<string, string> = {
    identifier: 'same tax or registration number',
    name: 'same name',
    similarName: 'similar name',
    contact: 'same contact details',
};

export function NewPartnerView() {
    const router = useRouter();
    const wantedRole = useSearchParams().get('role');
    const { can } = usePermissions();
    const toast = useToast();
    const [createPartner] = useCreatePartnerMutation();
    const { submit, busy, error } = useSubmit();

    const choices = roleChoices.filter(({ permission }) => can(permission));

    const [partyType, setPartyType] = useState<PartyType>('Organization');
    const [legalName, setLegalName] = useState('');
    const [displayName, setDisplayName] = useState('');
    const [externalReference, setExternalReference] = useState('');
    const [notes, setNotes] = useState('');
    const [roles, setRoles] = useState<RoleType[]>(() =>
        choices.filter(({ role }) => role === wantedRole).map(({ role }) => role),
    );
    const [duplicates, setDuplicates] = useState<DuplicateMatch[]>([]);
    const [reason, setReason] = useState('');

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        const answer: { response?: CreatePartnerResponse } = {};

        const sent = await submit(async () => {
            answer.response = await createPartner({
                partyType,
                legalName: legalName.trim(),
                displayName: orNull(displayName),
                notes: orNull(notes),
                externalReference: orNull(externalReference),
                roles,
                duplicateOverrideReason: duplicates.length > 0 ? orNull(reason) : null,
            }).unwrap();
        });

        if (!sent || !answer.response) return;

        // No id: nothing was saved, because similar partners exist
        if (answer.response.partnerId === null) {
            setDuplicates(answer.response.possibleDuplicates);
            return;
        }

        toast.success(`${answer.response.partnerCode} was created.`);
        router.push(`/master-data/business-partners/${answer.response.partnerId}`);
    }

    return (
        <>
            <PageHeader
                breadcrumb={[{ label: 'Business partners', href: '/master-data/business-partners' }, { label: 'New partner' }]}
                title="New business partner"
                description="Start with the basics. You add addresses, contacts and tax numbers on the next page."
            />

            <Card className="max-w-3xl p-6">
                <form onSubmit={onSubmit} className="space-y-6">
                    <FormError error={error} shown={['legalName', 'displayName']} />

                    <div className="grid gap-5 sm:grid-cols-2">
                        <Select label="Type" value={partyType} onChange={(e) => setPartyType(e.target.value as PartyType)}>
                            <option value="Organization">Organization</option>
                            <option value="Person">Person</option>
                        </Select>

                        <TextField
                            label="External reference"
                            value={externalReference}
                            onChange={(e) => setExternalReference(e.target.value)}
                            hint="Their number in another system."
                        />

                        <TextField
                            label={partyType === 'Person' ? 'Full name' : 'Legal name'}
                            required
                            value={legalName}
                            onChange={(e) => {
                                setLegalName(e.target.value);
                                setDuplicates([]); // the warning was about the other name
                            }}
                            error={fieldError(error, 'legalName')}
                        />

                        <TextField
                            label="Display name"
                            value={displayName}
                            onChange={(e) => setDisplayName(e.target.value)}
                            hint="Leave empty to use the name on the left."
                            error={fieldError(error, 'displayName')}
                        />
                    </div>

                    {choices.length > 0 && (
                        <fieldset>
                            <legend className="text-sm font-semibold text-ink-900">Roles</legend>
                            <div className="mt-3 flex flex-wrap gap-8">
                                {choices.map(({ role, hint }) => (
                                    <Checkbox
                                        key={role}
                                        label={role}
                                        hint={hint}
                                        checked={roles.includes(role)}
                                        onChange={(e) =>
                                            setRoles((now) =>
                                                e.target.checked ? [...now, role] : now.filter((name) => name !== role),
                                            )
                                        }
                                    />
                                ))}
                            </div>
                        </fieldset>
                    )}

                    <TextArea label="Notes" value={notes} onChange={(e) => setNotes(e.target.value)} />

                    {duplicates.length > 0 && (
                        <Alert tone="warning" title="This partner may already exist">
                            <ul className="mt-2 space-y-1">
                                {duplicates.map((match) => (
                                    <li key={match.id}>
                                        <Link
                                            href={`/master-data/business-partners/${match.id}`}
                                            target="_blank"
                                            className="font-semibold underline"
                                        >
                                            {match.displayName}
                                        </Link>{' '}
                                        {match.partnerCode} · {match.matchedOn.map((name) => matchNames[name] ?? name).join(', ')}
                                    </li>
                                ))}
                            </ul>

                            <div className="mt-4">
                                <TextField
                                    label="Why is this a different partner?"
                                    required
                                    value={reason}
                                    onChange={(e) => setReason(e.target.value)}
                                />
                            </div>
                        </Alert>
                    )}

                    <div className="flex justify-end gap-3 border-t border-line pt-6">
                        <ButtonLink href="/master-data/business-partners" variant="secondary">
                            Cancel
                        </ButtonLink>
                        <Button type="submit" loading={busy}>
                            {duplicates.length > 0 ? 'Create anyway' : 'Create partner'}
                        </Button>
                    </div>
                </form>
            </Card>
        </>
    );
}
