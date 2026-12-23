'use client';

import { useState } from 'react';
import type { ApiError } from '@/lib/api/errors';
import { useReactivateItemMutation } from '@/lib/api/itemsApi';
import type { ItemDetails } from '@/lib/api/masterDataTypes';
import { FormDialog } from '@/components/ui/FormDialog';
import { CategorySelect } from '../categories/CategorySelect';
import { FormError } from '../shared/FormError';
import { useSubmit } from '../shared/useSubmit';
import { AttributeFields } from './AttributeFields';
import { changedAttributes, toAttributeForm } from './attributeForm';
import { UnitFields } from './UnitFields';
import { toUnitForm, toUnitProfile } from './unitForm';
import { useCategories } from './useCategories';

interface ReactivateItemDialogProps {
    item: ItemDetails;
    reason: ApiError; // why the item could not simply be reactivated
    onClose: () => void;
}

// While an item is inactive, its category or units can be deactivated, or an attribute can become
// required. The person repairs that here, because an inactive item can't be edited.
export function ReactivateItemDialog({ item, reason, onClose }: ReactivateItemDialogProps) {
    const [reactivate] = useReactivateItemMutation();
    const { submit, busy, error } = useSubmit();
    const { allowed: seesCategories, categories, attributesOf } = useCategories();

    const savedAttributes = toAttributeForm(item.attributes);
    const [categoryId, setCategoryId] = useState(item.categoryId ?? '');
    const [units, setUnits] = useState(() => toUnitForm(item.units));
    const [attributes, setAttributes] = useState(savedAttributes);

    const definitions = attributesOf(categoryId);

    async function onSubmit() {
        const saved = await submit(
            () =>
                reactivate({
                    itemId: item.id,
                    fixes: {
                        newCategoryId: categoryId && categoryId !== item.categoryId ? categoryId : null,
                        units: toUnitProfile(units),
                        attributes: changedAttributes(attributes, savedAttributes, definitions),
                    },
                }).unwrap(),
            'The item was reactivated.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title={`Reactivate ${item.name}`} submitLabel="Reactivate" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error ?? reason} />

            <p className="text-sm text-slate-500">Something changed while the item was inactive. Correct it to continue.</p>

            {seesCategories && (
                <CategorySelect
                    label="Category"
                    categories={categories}
                    value={categoryId}
                    onChange={setCategoryId}
                    empty={item.categoryId ? 'Keep the current category' : 'None'}
                />
            )}

            {item.units && <UnitFields form={units} required onChange={setUnits} />}

            <AttributeFields definitions={definitions} values={attributes} onChange={setAttributes} />
        </FormDialog>
    );
}
