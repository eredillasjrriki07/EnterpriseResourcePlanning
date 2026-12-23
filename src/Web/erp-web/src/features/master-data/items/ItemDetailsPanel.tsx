'use client';

import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import { useUpdateItemMutation } from '@/lib/api/itemsApi';
import type { ItemDetails } from '@/lib/api/masterDataTypes';
import { Button } from '@/components/ui/Button';
import { Checkbox } from '@/components/ui/Checkbox';
import { Panel } from '@/components/ui/Panel';
import { TextArea } from '@/components/ui/TextArea';
import { TextField } from '@/components/ui/TextField';
import { CategorySelect } from '../categories/CategorySelect';
import { FormError } from '../shared/FormError';
import { orNull } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';
import { AttributeFields } from './AttributeFields';
import { changedAttributes, toAttributeForm } from './attributeForm';
import { useCategories } from './useCategories';

interface ItemDetailsPanelProps {
    item: ItemDetails;
    canEdit: boolean;
    onReload: () => void;
}

// The parent gives this key={item.version}, so the form starts again from the saved values
export function ItemDetailsPanel({ item, canEdit, onReload }: ItemDetailsPanelProps) {
    const [updateItem] = useUpdateItemMutation();
    const { submit, busy, error } = useSubmit();
    const { allowed: seesCategories, categories, attributesOf } = useCategories();

    const savedAttributes = toAttributeForm(item.attributes);

    const [name, setName] = useState(item.name);
    const [itemCode, setItemCode] = useState(item.itemCode);
    const [description, setDescription] = useState(item.description ?? '');
    const [categoryId, setCategoryId] = useState(item.categoryId ?? '');
    const [isSellable, setIsSellable] = useState(item.isSellable);
    const [isPurchasable, setIsPurchasable] = useState(item.isPurchasable);
    const [attributes, setAttributes] = useState(savedAttributes);

    const definitions = attributesOf(categoryId);
    const changes = changedAttributes(attributes, savedAttributes, definitions);

    const dirty =
        name.trim() !== item.name ||
        itemCode.trim() !== item.itemCode ||
        orNull(description) !== item.description ||
        (categoryId || null) !== item.categoryId ||
        isSellable !== item.isSellable ||
        isPurchasable !== item.isPurchasable ||
        changes !== null;

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        await submit(
            () =>
                updateItem({
                    itemId: item.id,
                    itemCode: itemCode.trim(),
                    name: name.trim(),
                    description: orNull(description),
                    categoryId: categoryId || null,
                    isSellable,
                    isPurchasable,
                    attributes: changes,
                    version: item.version,
                }).unwrap(),
            'Saved.',
        );
    }

    return (
        <Panel title="Details">
            <form onSubmit={onSubmit} className="space-y-5">
                <FormError error={error} shown={['name', 'itemCode']} onReload={onReload} />

                <div className="grid gap-5 sm:grid-cols-2">
                    <TextField
                        label="Name"
                        required
                        readOnly={!canEdit}
                        value={name}
                        onChange={(e) => setName(e.target.value)}
                        error={fieldError(error, 'name')}
                    />
                    <TextField
                        label="Item code"
                        required
                        readOnly={!canEdit}
                        value={itemCode}
                        onChange={(e) => setItemCode(e.target.value)}
                        error={fieldError(error, 'itemCode')}
                    />
                </div>

                <TextArea
                    label="Description"
                    readOnly={!canEdit}
                    value={description}
                    onChange={(e) => setDescription(e.target.value)}
                />

                {seesCategories ? (
                    <CategorySelect
                        label="Category"
                        categories={categories}
                        disabled={!canEdit}
                        value={categoryId}
                        onChange={setCategoryId}
                        empty="None"
                    />
                ) : (
                    <TextField label="Category" readOnly value={item.categoryName ?? 'None'} />
                )}

                <div className="flex flex-wrap gap-8">
                    <Checkbox
                        label="Can be sold"
                        disabled={!canEdit}
                        checked={isSellable}
                        onChange={(e) => setIsSellable(e.target.checked)}
                    />
                    <Checkbox
                        label="Can be purchased"
                        disabled={!canEdit}
                        checked={isPurchasable}
                        onChange={(e) => setIsPurchasable(e.target.checked)}
                    />
                </div>

                {seesCategories ? (
                    <AttributeFields
                        definitions={definitions}
                        values={attributes}
                        readOnly={!canEdit}
                        onChange={setAttributes}
                    />
                ) : (
                    item.attributes.length > 0 && (
                        <dl className="space-y-2 text-sm">
                            {item.attributes.map((attribute) => (
                                <div key={attribute.code} className="flex justify-between gap-4">
                                    <dt className="text-slate-500">{attribute.label}</dt>
                                    <dd className="font-medium">{attribute.value}</dd>
                                </div>
                            ))}
                        </dl>
                    )
                )}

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
