'use client';

import { useRouter } from 'next/navigation';
import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import { useCreateItemMutation } from '@/lib/api/itemsApi';
import type { ItemType } from '@/lib/api/masterDataTypes';
import { PageHeader } from '@/components/layout/PageHeader';
import { Button, ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Checkbox } from '@/components/ui/Checkbox';
import { TextArea } from '@/components/ui/TextArea';
import { TextField } from '@/components/ui/TextField';
import { CategorySelect } from '../categories/CategorySelect';
import { FormError } from '../shared/FormError';
import { OptionSelect } from '../shared/OptionSelect';
import { orNull } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';
import { AttributeFields } from './AttributeFields';
import { changedAttributes, type AttributeForm } from './attributeForm';
import { UnitFields } from './UnitFields';
import { toUnitForm, toUnitProfile } from './unitForm';
import { useCategories } from './useCategories';

const itemTypes: ItemType[] = ['Stocked', 'NonStock', 'Service'];

export function NewItemView() {
    const router = useRouter();
    const [createItem] = useCreateItemMutation();
    const { submit, busy, error } = useSubmit();
    const { allowed: seesCategories, categories, attributesOf } = useCategories();

    const [name, setName] = useState('');
    const [itemCode, setItemCode] = useState('');
    const [description, setDescription] = useState('');
    const [itemType, setItemType] = useState<ItemType>('Stocked');
    const [categoryId, setCategoryId] = useState('');
    const [isSellable, setIsSellable] = useState(true);
    const [isPurchasable, setIsPurchasable] = useState(true);
    const [units, setUnits] = useState(() => toUnitForm(null));
    const [attributes, setAttributes] = useState<AttributeForm>({});

    const definitions = attributesOf(categoryId);

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        let id = '';

        const saved = await submit(async () => {
            id = (
                await createItem({
                    itemCode: orNull(itemCode),
                    name: name.trim(),
                    description: orNull(description),
                    itemType,
                    categoryId: categoryId || null,
                    isSellable,
                    isPurchasable,
                    units: toUnitProfile(units),
                    attributes: changedAttributes(attributes, {}, definitions),
                }).unwrap()
            ).itemId;
        }, 'Item created.');

        if (saved) router.push(`/master-data/items/${id}`);
    }

    return (
        <>
            <PageHeader
                breadcrumb={[{ label: 'Items', href: '/master-data/items' }, { label: 'New item' }]}
                title="New item"
                description="You add barcodes, packaging and suppliers on the next page."
            />

            <Card className="max-w-3xl p-6">
                <form onSubmit={onSubmit} className="space-y-6">
                    <FormError error={error} shown={['name', 'itemCode']} />

                    <div className="grid gap-5 sm:grid-cols-2">
                        <TextField
                            label="Name"
                            required
                            value={name}
                            onChange={(e) => setName(e.target.value)}
                            error={fieldError(error, 'name')}
                        />
                        <TextField
                            label="Item code"
                            value={itemCode}
                            onChange={(e) => setItemCode(e.target.value)}
                            error={fieldError(error, 'itemCode')}
                            hint="Leave empty to generate one."
                        />
                        <OptionSelect label="Type" options={itemTypes} value={itemType} onChange={setItemType} />
                        {seesCategories && (
                            <CategorySelect
                                label="Category"
                                categories={categories}
                                value={categoryId}
                                onChange={setCategoryId}
                                empty="None"
                            />
                        )}
                    </div>

                    <TextArea label="Description" value={description} onChange={(e) => setDescription(e.target.value)} />

                    <div className="flex flex-wrap gap-8">
                        <Checkbox label="Can be sold" checked={isSellable} onChange={(e) => setIsSellable(e.target.checked)} />
                        <Checkbox
                            label="Can be purchased"
                            checked={isPurchasable}
                            onChange={(e) => setIsPurchasable(e.target.checked)}
                        />
                    </div>

                    <UnitFields form={units} required={itemType === 'Stocked'} onChange={setUnits} />

                    <AttributeFields definitions={definitions} values={attributes} onChange={setAttributes} />

                    <div className="flex justify-end gap-3 border-t border-line pt-6">
                        <ButtonLink href="/master-data/items" variant="secondary">
                            Cancel
                        </ButtonLink>
                        <Button type="submit" loading={busy}>
                            Create item
                        </Button>
                    </div>
                </form>
            </Card>
        </>
    );
}
