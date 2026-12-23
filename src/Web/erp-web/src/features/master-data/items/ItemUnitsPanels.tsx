'use client';

import { useState } from 'react';
import { useAddItemConversionMutation, useRemoveItemPartMutation, useSetUnitProfileMutation } from '@/lib/api/itemsApi';
import type { ItemDetails } from '@/lib/api/masterDataTypes';
import { Button } from '@/components/ui/Button';
import { FormDialog } from '@/components/ui/FormDialog';
import { Panel } from '@/components/ui/Panel';
import { TextField } from '@/components/ui/TextField';
import { CollectionPanel } from '../shared/CollectionPanel';
import { FormError } from '../shared/FormError';
import { formatFactor, orNull } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';
import { FactorFields } from '../units/UnitDialogs';
import { UnitSelect } from '../units/UnitSelect';
import { useUnits } from '../units/useUnits';
import { UnitFields } from './UnitFields';
import { toUnitForm, toUnitProfile } from './unitForm';

export function UnitProfilePanel({ item, canEdit }: { item: ItemDetails; canEdit: boolean }) {
    const { allowed, codeOf } = useUnits();
    const [editing, setEditing] = useState(false);

    if (!allowed) return null;

    const rows = item.units
        ? [
            ['Base unit', codeOf(item.units.baseUomId)],
            ['Sales unit', codeOf(item.units.salesUomId)],
            ['Purchase unit', codeOf(item.units.purchaseUomId)],
            ['Allowed units', item.units.allowedUomIds.map(codeOf).join(', ')],
        ]
        : [];

    return (
        <Panel
            title="Units"
            action={
                canEdit && (
                    <Button variant="secondary" size="sm" aria-label="Edit the units" onClick={() => setEditing(true)}>
                        Edit
                    </Button>
                )
            }
        >
            {item.units ? (
                <dl className="space-y-2 text-sm">
                    {rows.map(([term, value]) => (
                        <div key={term} className="flex justify-between gap-4">
                            <dt className="shrink-0 text-slate-500">{term}</dt>
                            <dd className="min-w-0 text-right font-medium">{value}</dd>
                        </div>
                    ))}
                </dl>
            ) : (
                <p className="text-sm text-slate-500">This item has no units.</p>
            )}

            {editing && <UnitProfileDialog item={item} onClose={() => setEditing(false)} />}
        </Panel>
    );
}

function UnitProfileDialog({ item, onClose }: { item: ItemDetails; onClose: () => void }) {
    const [setUnitProfile] = useSetUnitProfileMutation();
    const reload = useReload('Item', onClose);
    const { submit, busy, error } = useSubmit();
    const [form, setForm] = useState(() => toUnitForm(item.units));

    async function onSubmit() {
        const units = toUnitProfile(form);

        if (!units) return;

        const saved = await submit(
            () => setUnitProfile({ itemId: item.id, units, version: item.version }).unwrap(),
            'Saved.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title="Edit the units" submitLabel="Save changes" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} onReload={reload} />
            <UnitFields form={form} required onChange={setForm} />
        </FormDialog>
    );
}

export function PackagingPanel({ item, canEdit }: { item: ItemDetails; canEdit: boolean }) {
    const { allowed, codeOf } = useUnits();
    const [remove] = useRemoveItemPartMutation();
    const [adding, setAdding] = useState(false);

    if (!allowed) return null;

    return (
        <>
            <CollectionPanel
                title="Packaging"
                description="Conversions of this item only, for example 1 box = 12 pieces."
                rows={item.conversions}
                empty="No packaging yet."
                nameOf={(row) => `the packaging ${codeOf(row.fromUomId)} to ${codeOf(row.toUomId)}`}
                addLabel="Add packaging"
                onAdd={canEdit ? () => setAdding(true) : undefined}
                onRemove={
                    canEdit
                        ? (row) => remove({ itemId: item.id, part: 'conversions', id: row.id }).unwrap()
                        : undefined
                }
                columns={[
                    {
                        header: 'Conversion',
                        cell: (row) => (
                            <span className="font-semibold">
                                1 {codeOf(row.fromUomId)} = {formatFactor(row.numerator, row.denominator)}{' '}
                                {codeOf(row.toUomId)}
                            </span>
                        ),
                    },
                    { header: 'Label', cell: (row) => row.label ?? '—' },
                ]}
            />

            {adding && <PackagingDialog item={item} onClose={() => setAdding(false)} />}
        </>
    );
}

function PackagingDialog({ item, onClose }: { item: ItemDetails; onClose: () => void }) {
    const [addConversion] = useAddItemConversionMutation();
    const { submit, busy, error } = useSubmit();

    const [fromUomId, setFromUomId] = useState('');
    const [toUomId, setToUomId] = useState(item.units?.baseUomId ?? '');
    const [numerator, setNumerator] = useState('');
    const [denominator, setDenominator] = useState('1');
    const [label, setLabel] = useState('');

    async function onSubmit() {
        const saved = await submit(
            () =>
                addConversion({
                    itemId: item.id,
                    conversion: {
                        fromUomId,
                        toUomId,
                        numerator: Number(numerator),
                        denominator: Number(denominator),
                        label: orNull(label),
                    },
                }).unwrap(),
            'Packaging added. You can now allow the unit under Units.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title="Add packaging" submitLabel="Add packaging" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} />

            <div className="grid gap-5 sm:grid-cols-2">
                <UnitSelect label="From" required value={fromUomId} onChange={setFromUomId} />
                <UnitSelect label="To" required value={toUomId} onChange={setToUomId} />
            </div>

            <FactorFields
                numerator={numerator}
                denominator={denominator}
                onNumerator={setNumerator}
                onDenominator={setDenominator}
            />

            <TextField label="Label" placeholder="Carton of 12" value={label} onChange={(e) => setLabel(e.target.value)} />
        </FormDialog>
    );
}
