'use client';

import { useState } from 'react';
import {
    useAddSupplierReferenceMutation,
    useRemoveItemPartMutation,
    useUpdateSupplierReferenceMutation,
} from '@/lib/api/itemsApi';
import type { ItemDetails, PartnerListItem, SupplierReference } from '@/lib/api/masterDataTypes';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Badge } from '@/components/ui/Badge';
import { Checkbox } from '@/components/ui/Checkbox';
import { FormDialog } from '@/components/ui/FormDialog';
import { TextField } from '@/components/ui/TextField';
import { PartnerPicker } from '../partners/PartnerPicker';
import { CollectionPanel } from '../shared/CollectionPanel';
import { FormError } from '../shared/FormError';
import { orNull } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';
import { UnitSelect } from '../units/UnitSelect';
import { useUnits } from '../units/useUnits';

export function SupplierReferencesPanel({ item }: { item: ItemDetails }) {
    const { can } = usePermissions();
    const { allowed: seesUnits, codeOf } = useUnits();
    const [remove] = useRemoveItemPartMutation();
    const [open, setOpen] = useState<SupplierReference | 'new' | null>(null);

    if (!can(P.SuppliersView)) return null;

    const canEdit = item.status === 'Active' && can(P.SuppliersUpdate);

    return (
        <>
            <CollectionPanel
                title="Suppliers"
                description="Who sells this item to you, and what they call it."
                rows={item.supplierReferences}
                empty="No suppliers yet."
                nameOf={(row) => row.supplierName}
                addLabel="Add supplier"
                onAdd={canEdit ? () => setOpen('new') : undefined}
                onEdit={canEdit ? setOpen : undefined}
                onRemove={
                    canEdit
                        ? (row) => remove({ itemId: item.id, part: 'supplier-references', id: row.id }).unwrap()
                        : undefined
                }
                columns={[
                    {
                        header: 'Supplier',
                        cell: (row) => (
                            <span className="flex flex-wrap items-center gap-2">
                                <span className="font-semibold">{row.supplierName}</span>
                                {row.isPreferred && <Badge tone="blue">Preferred</Badge>}
                            </span>
                        ),
                    },
                    {
                        header: 'Their code',
                        cell: (row) => (
                            <>
                                {row.supplierItemCode}
                                {row.supplierDescription && (
                                    <span className="block text-slate-500">{row.supplierDescription}</span>
                                )}
                            </>
                        ),
                    },
                    ...(seesUnits
                        ? [{ header: 'Unit', cell: (row: SupplierReference) => codeOf(row.defaultPurchaseUomId) }]
                        : []),
                    { header: 'Lead time', cell: (row) => (row.leadTimeDays === null ? '—' : `${row.leadTimeDays} days`) },
                ]}
            />

            {open && <SupplierReferenceDialog item={item} value={open === 'new' ? null : open} onClose={() => setOpen(null)} />}
        </>
    );
}

interface SupplierReferenceDialogProps {
    item: ItemDetails;
    value: SupplierReference | null; // null = a new one
    onClose: () => void;
}

function SupplierReferenceDialog({ item, value, onClose }: SupplierReferenceDialogProps) {
    const { allowed: seesUnits } = useUnits();
    const [addReference] = useAddSupplierReferenceMutation();
    const [updateReference] = useUpdateSupplierReferenceMutation();
    const reload = useReload('Item', onClose);
    const { submit, busy, error } = useSubmit();

    const [supplier, setSupplier] = useState<PartnerListItem | null>(null);
    const [code, setCode] = useState(value?.supplierItemCode ?? '');
    const [description, setDescription] = useState(value?.supplierDescription ?? '');
    const [isPreferred, setIsPreferred] = useState(value?.isPreferred ?? false);
    const [unitId, setUnitId] = useState(value?.defaultPurchaseUomId ?? '');
    const [leadTime, setLeadTime] = useState(value?.leadTimeDays?.toString() ?? '');

    async function onSubmit() {
        const input = {
            itemId: item.id,
            supplierItemCode: code.trim(),
            supplierDescription: orNull(description),
            isPreferred,
            defaultPurchaseUomId: unitId || null,
            leadTimeDays: leadTime === '' ? null : Number(leadTime),
        };

        const saved = await submit(async () => {
            if (value) await updateReference({ ...input, id: value.id, version: value.version }).unwrap();
            else if (supplier) await addReference({ ...input, supplierPartnerId: supplier.id }).unwrap();
        }, value ? 'Saved.' : 'Supplier added.');

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={value ? `Edit ${value.supplierName}` : 'Add a supplier'}
            submitLabel={value ? 'Save changes' : 'Add supplier'}
            loading={busy}
            disabled={!value && !supplier}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            {!value && <PartnerPicker label="Supplier" kind="suppliers" value={supplier} onChange={setSupplier} />}

            <TextField label="Their item code" required value={code} onChange={(e) => setCode(e.target.value)} />
            <TextField label="Their description" value={description} onChange={(e) => setDescription(e.target.value)} />

            <div className="grid gap-5 sm:grid-cols-2">
                {seesUnits && (
                    <UnitSelect
                        label="Purchase unit"
                        empty="None"
                        only={item.units?.allowedUomIds ?? []}
                        value={unitId}
                        onChange={setUnitId}
                    />
                )}
                <TextField
                    label="Lead time (days)"
                    type="number"
                    min={0}
                    step={1}
                    value={leadTime}
                    onChange={(e) => setLeadTime(e.target.value)}
                />
            </div>

            <Checkbox
                label="Preferred supplier"
                checked={isPreferred}
                onChange={(e) => setIsPreferred(e.target.checked)}
            />
        </FormDialog>
    );
}
