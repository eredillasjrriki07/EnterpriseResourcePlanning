'use client';

import { useState } from 'react';
import { useAddItemIdentifierMutation, useRemoveItemPartMutation } from '@/lib/api/itemsApi';
import type { ItemDetails, ItemIdentifierType } from '@/lib/api/masterDataTypes';
import { Badge } from '@/components/ui/Badge';
import { Checkbox } from '@/components/ui/Checkbox';
import { FormDialog } from '@/components/ui/FormDialog';
import { TextField } from '@/components/ui/TextField';
import { CollectionPanel } from '../shared/CollectionPanel';
import { FormError } from '../shared/FormError';
import { OptionSelect } from '../shared/OptionSelect';
import { label, orNull } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';

const types: ItemIdentifierType[] = ['Gtin', 'Barcode', 'ManufacturerPartNumber', 'Other'];

export function ItemIdentifiersPanel({ item, canEdit }: { item: ItemDetails; canEdit: boolean }) {
    const [remove] = useRemoveItemPartMutation();
    const [adding, setAdding] = useState(false);

    return (
        <>
            <CollectionPanel
                title="Identifiers"
                description="GTINs, barcodes and part numbers."
                rows={item.identifiers}
                empty="No identifiers yet."
                nameOf={(row) => row.value}
                addLabel="Add identifier"
                onAdd={canEdit ? () => setAdding(true) : undefined}
                onRemove={
                    canEdit
                        ? (row) => remove({ itemId: item.id, part: 'identifiers', id: row.id }).unwrap()
                        : undefined
                }
                columns={[
                    {
                        header: 'Value',
                        cell: (row) => (
                            <span className="flex flex-wrap items-center gap-2">
                                <span className="break-all font-mono text-xs">{row.value}</span>
                                {row.isPrimary && <Badge tone="blue">Primary</Badge>}
                            </span>
                        ),
                    },
                    { header: 'Type', cell: (row) => label(row.type) },
                    { header: 'Scope', cell: (row) => row.scope ?? '—' },
                ]}
            />

            {adding && <IdentifierDialog itemId={item.id} onClose={() => setAdding(false)} />}
        </>
    );
}

function IdentifierDialog({ itemId, onClose }: { itemId: string; onClose: () => void }) {
    const [addIdentifier] = useAddItemIdentifierMutation();
    const { submit, busy, error } = useSubmit();

    const [type, setType] = useState<ItemIdentifierType>('Barcode');
    const [value, setValue] = useState('');
    const [scope, setScope] = useState('');
    const [isPrimary, setIsPrimary] = useState(false);

    async function onSubmit() {
        const saved = await submit(
            () =>
                addIdentifier({
                    itemId,
                    identifier: { type, value: value.trim(), scope: orNull(scope), isPrimary },
                }).unwrap(),
            'Identifier added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title="Add an identifier" submitLabel="Add identifier" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} />

            <OptionSelect label="Type" options={types} value={type} onChange={setType} />
            <TextField label="Value" required value={value} onChange={(e) => setValue(e.target.value)} />
            <TextField
                label="Scope"
                value={scope}
                onChange={(e) => setScope(e.target.value)}
                hint="Who gave the number, for example the manufacturer. Optional."
            />
            <Checkbox
                label="Primary"
                hint="The first choice among the identifiers of this type."
                checked={isPrimary}
                onChange={(e) => setIsPrimary(e.target.checked)}
            />
        </FormDialog>
    );
}
