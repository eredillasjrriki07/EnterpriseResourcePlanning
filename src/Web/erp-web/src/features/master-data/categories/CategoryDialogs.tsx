'use client';

import { useState } from 'react';
import type { CategoryDetails } from '@/lib/api/masterDataTypes';
import { useCreateCategoryMutation, useMoveCategoryMutation } from '@/lib/api/categoriesApi';
import { FormDialog } from '@/components/ui/FormDialog';
import { TextArea } from '@/components/ui/TextArea';
import { TextField } from '@/components/ui/TextField';
import { FormError } from '../shared/FormError';
import { orNull } from '../shared/text';
import { useReload } from '../shared/useReload';
import { useSubmit } from '../shared/useSubmit';
import { CategorySelect } from './CategorySelect';
import type { FlatCategory } from './tree';

interface NewCategoryDialogProps {
    categories: FlatCategory[];
    parentId: string | null; // the category that is open now
    onClose: () => void;
    onCreated: (id: string) => void;
}

export function NewCategoryDialog({ categories, parentId, onClose, onCreated }: NewCategoryDialogProps) {
    const [createCategory] = useCreateCategoryMutation();
    const { submit, busy, error } = useSubmit();

    const [name, setName] = useState('');
    const [code, setCode] = useState('');
    const [description, setDescription] = useState('');
    const [parent, setParent] = useState(parentId ?? '');
    const [sortOrder, setSortOrder] = useState('0');

    async function onSubmit() {
        let id = '';

        const saved = await submit(async () => {
            id = (
                await createCategory({
                    categoryCode: orNull(code),
                    name: name.trim(),
                    description: orNull(description),
                    parentCategoryId: parent || null,
                    sortOrder: Number(sortOrder),
                }).unwrap()
            ).categoryId;
        }, 'Category created.');

        if (saved) onCreated(id);
    }

    return (
        <FormDialog title="New category" submitLabel="Create category" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} />

            <TextField label="Name" required value={name} onChange={(e) => setName(e.target.value)} />

            <CategorySelect
                label="Parent category"
                categories={categories}
                value={parent}
                onChange={setParent}
                empty="None (top level)"
            />

            <div className="grid gap-5 sm:grid-cols-2">
                <TextField
                    label="Code"
                    value={code}
                    onChange={(e) => setCode(e.target.value)}
                    hint="Leave empty to generate one."
                />
                <TextField
                    label="Sort order"
                    type="number"
                    required
                    value={sortOrder}
                    onChange={(e) => setSortOrder(e.target.value)}
                />
            </div>

            <TextArea label="Description" value={description} onChange={(e) => setDescription(e.target.value)} />
        </FormDialog>
    );
}

interface MoveCategoryDialogProps {
    category: CategoryDetails;
    categories: FlatCategory[];
    onClose: () => void;
}

export function MoveCategoryDialog({ category, categories, onClose }: MoveCategoryDialogProps) {
    const [moveCategory] = useMoveCategoryMutation();
    const reload = useReload('Category', onClose);
    const { submit, busy, error } = useSubmit();
    const [parent, setParent] = useState(category.parentCategoryId ?? '');

    // A category can't move below itself
    const possible = categories.filter((candidate) => !candidate.path.includes(category.id));

    async function onSubmit() {
        const saved = await submit(
            () =>
                moveCategory({
                    id: category.id,
                    newParentCategoryId: parent || null,
                    version: category.version,
                }).unwrap(),
            'Category moved.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog
            title={`Move ${category.name}`}
            submitLabel="Move"
            loading={busy}
            disabled={parent === (category.parentCategoryId ?? '')}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} onReload={reload} />

            <CategorySelect
                label="New parent"
                categories={possible}
                value={parent}
                onChange={setParent}
                empty="None (top level)"
            />

            <p className="text-sm text-slate-500">The categories below it move with it.</p>
        </FormDialog>
    );
}
