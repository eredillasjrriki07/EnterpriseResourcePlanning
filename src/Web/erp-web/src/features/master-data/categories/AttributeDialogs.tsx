'use client';

import { useState } from 'react';
import type { AllowedValue, AttributeDataType, AttributeDefinition } from '@/lib/api/masterDataTypes';
import {
    useAddAllowedValueMutation,
    useCreateAttributeMutation,
    useUpdateAllowedValueMutation,
} from '@/lib/api/categoriesApi';
import { Checkbox } from '@/components/ui/Checkbox';
import { FormDialog } from '@/components/ui/FormDialog';
import { Select } from '@/components/ui/Select';
import { TextField } from '@/components/ui/TextField';
import { FormError } from '../shared/FormError';
import { label as nameOf } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';
import { CategoryPicker } from './CategoryPicker';
import type { FlatCategory } from './tree';

const dataTypes: AttributeDataType[] = ['Text', 'Number', 'Boolean', 'Date', 'Lookup'];

interface NewAttributeDialogProps {
    categories: FlatCategory[];
    onClose: () => void;
    onCreated: (id: string) => void;
}

export function NewAttributeDialog({ categories, onClose, onCreated }: NewAttributeDialogProps) {
    const [createAttribute] = useCreateAttributeMutation();
    const { submit, busy, error } = useSubmit();

    const [code, setCode] = useState('');
    const [label, setLabel] = useState('');
    const [dataType, setDataType] = useState<AttributeDataType>('Text');
    const [isRequired, setIsRequired] = useState(false);
    const [categoryIds, setCategoryIds] = useState<string[]>([]);

    async function onSubmit() {
        let id = '';

        const saved = await submit(async () => {
            id = (
                await createAttribute({
                    code: code.trim(),
                    label: label.trim(),
                    dataType,
                    isRequired,
                    applicableCategoryIds: categoryIds,
                }).unwrap()
            ).id;
        }, 'Attribute created.');

        if (saved) onCreated(id);
    }

    return (
        <FormDialog title="New attribute" submitLabel="Create attribute" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Label" required value={label} onChange={(e) => setLabel(e.target.value)} />
                <TextField
                    label="Code"
                    required
                    value={code}
                    onChange={(e) => setCode(e.target.value)}
                    hint="Cannot be changed later."
                />
            </div>

            <Select label="Type" value={dataType} onChange={(e) => setDataType(e.target.value as AttributeDataType)}>
                {dataTypes.map((type) => (
                    <option key={type} value={type}>
                        {nameOf(type)}
                    </option>
                ))}
            </Select>

            {dataType === 'Lookup' && (
                <p className="text-sm text-slate-500">Add the values after you create the attribute.</p>
            )}

            <Checkbox
                label="Required"
                hint="Items must have a value for it."
                checked={isRequired}
                onChange={(e) => setIsRequired(e.target.checked)}
            />

            <CategoryPicker categories={categories} selected={categoryIds} onChange={setCategoryIds} />
        </FormDialog>
    );
}

interface AllowedValueDialogProps {
    attribute: AttributeDefinition;
    value: AllowedValue | null; // null = a new value
    onClose: () => void;
}

export function AllowedValueDialog({ attribute, value, onClose }: AllowedValueDialogProps) {
    const [addValue] = useAddAllowedValueMutation();
    const [updateValue] = useUpdateAllowedValueMutation();
    const reload = useReload('Attributes', onClose);
    const { submit, busy, error } = useSubmit();

    const [code, setCode] = useState(value?.code ?? '');
    const [label, setLabel] = useState(value?.label ?? '');
    const [sortOrder, setSortOrder] = useState(String(value?.sortOrder ?? attribute.allowedValues.length + 1));
    const [isActive, setIsActive] = useState(value?.isActive ?? true);

    async function onSubmit() {
        const input = { id: attribute.id, code: code.trim(), label: label.trim(), sortOrder: Number(sortOrder) };

        const saved = await submit(
            () =>
                value
                    ? updateValue({ ...input, isActive, version: attribute.version }).unwrap()
                    : addValue(input).unwrap(),
            value ? 'Saved.' : 'Value added.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={value ? `Edit ${value.label}` : 'Add a value'}
            submitLabel={value ? 'Save changes' : 'Add value'}
            loading={busy}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField label="Label" required value={label} onChange={(e) => setLabel(e.target.value)} />
                <TextField label="Code" required readOnly={value !== null} value={code} onChange={(e) => setCode(e.target.value)} />
            </div>

            <TextField
                label="Sort order"
                type="number"
                required
                value={sortOrder}
                onChange={(e) => setSortOrder(e.target.value)}
            />

            {value && (
                <Checkbox
                    label="Active"
                    hint="An inactive value stays on the items that have it, but can no longer be chosen."
                    checked={isActive}
                    onChange={(e) => setIsActive(e.target.checked)}
                />
            )}
        </FormDialog>
    );
}
