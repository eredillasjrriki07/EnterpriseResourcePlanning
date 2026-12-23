'use client';

import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import type { PartnerDetails } from '@/lib/api/masterDataTypes';
import { useUpdatePartnerMutation } from '@/lib/api/partnersApi';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { TextArea } from '@/components/ui/TextArea';
import { TextField } from '@/components/ui/TextField';
import { FormError } from '../shared/FormError';
import { orNull } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';

interface PartnerDetailsPanelProps {
    partner: PartnerDetails;
    canEdit: boolean;
    onReload: () => void;
}

// The parent gives this key={partner.version}, so the form starts again from the saved values
export function PartnerDetailsPanel({ partner, canEdit, onReload }: PartnerDetailsPanelProps) {
    const [updatePartner] = useUpdatePartnerMutation();
    const { submit, busy, error } = useSubmit();

    const [partnerCode, setPartnerCode] = useState(partner.partnerCode);
    const [legalName, setLegalName] = useState(partner.legalName);
    const [displayName, setDisplayName] = useState(partner.displayName);
    const [externalReference, setExternalReference] = useState(partner.externalReference ?? '');
    const [notes, setNotes] = useState(partner.notes ?? '');

    const dirty =
        partnerCode.trim() !== partner.partnerCode ||
        legalName.trim() !== partner.legalName ||
        displayName.trim() !== partner.displayName ||
        orNull(externalReference) !== partner.externalReference ||
        orNull(notes) !== partner.notes;

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        await submit(
            () =>
                updatePartner({
                    partnerId: partner.id,
                    partnerCode: partnerCode.trim(),
                    legalName: legalName.trim(),
                    displayName: orNull(displayName),
                    externalReference: orNull(externalReference),
                    notes: orNull(notes),
                    version: partner.version,
                }).unwrap(),
            'Saved.',
        );
    }

    return (
        <Panel title="Details">
            <form onSubmit={onSubmit} className="space-y-5">
                <FormError error={error} shown={['partnerCode', 'legalName', 'displayName']} onReload={onReload} />

                <div className="grid gap-5 sm:grid-cols-2">
                    <TextField
                        label={partner.partyType === 'Person' ? 'Full name' : 'Legal name'}
                        required
                        readOnly={!canEdit}
                        value={legalName}
                        onChange={(e) => setLegalName(e.target.value)}
                        error={fieldError(error, 'legalName')}
                    />
                    <TextField
                        label="Display name"
                        readOnly={!canEdit}
                        value={displayName}
                        onChange={(e) => setDisplayName(e.target.value)}
                        error={fieldError(error, 'displayName')}
                    />
                    <TextField
                        label="Partner code"
                        required
                        readOnly={!canEdit}
                        value={partnerCode}
                        onChange={(e) => setPartnerCode(e.target.value)}
                        error={fieldError(error, 'partnerCode')}
                    />
                    <TextField
                        label="External reference"
                        readOnly={!canEdit}
                        value={externalReference}
                        onChange={(e) => setExternalReference(e.target.value)}
                    />
                </div>

                <TextArea label="Notes" readOnly={!canEdit} value={notes} onChange={(e) => setNotes(e.target.value)} />

                {canEdit && (
                    <div className="flex justify-end">
                        <Button type="submit" loading={busy} disabled={!dirty}>
                            Save changes
                        </Button>
                    </div>
                )}
            </form>
        </Panel>
    );
}
