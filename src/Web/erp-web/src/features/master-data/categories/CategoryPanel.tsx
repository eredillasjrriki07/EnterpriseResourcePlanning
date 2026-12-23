'use client';

import { useState, type FormEvent } from 'react';
import { fieldError } from '@/lib/api/errors';
import type { CategoryDetails } from '@/lib/api/masterDataTypes';
import { useSetCategoryActiveMutation, useUpdateCategoryMutation } from '@/lib/api/categoriesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { TextArea } from '@/components/ui/TextArea';
import { TextField } from '@/components/ui/TextField';
import { ActiveButton } from '../shared/ActiveButton';
import { FormError } from '../shared/FormError';
import { StatusBadge } from '../shared/StatusBadge';
import { orNull } from '../shared/text';
import { useSubmit } from '../shared/useSubmit';
import { MoveCategoryDialog } from './CategoryDialogs';
import type { FlatCategory } from './tree';

interface CategoryPanelProps {
    category: CategoryDetails;
    categories: FlatCategory[];
    onReload: () => void;
}

// The parent gives this a key with the version, so the form starts again from the saved values
export function CategoryPanel({ category, categories, onReload }: CategoryPanelProps) {
    const { can } = usePermissions();
    const [updateCategory] = useUpdateCategoryMutation();
    const [setActive, { isLoading: changing }] = useSetCategoryActiveMutation();
    const { submit, busy, error } = useSubmit();

    const [name, setName] = useState(category.name);
    const [description, setDescription] = useState(category.description ?? '');
    const [sortOrder, setSortOrder] = useState(String(category.sortOrder));
    const [moving, setMoving] = useState(false);

    const active = category.status === 'Active';
    const canEdit = active && can(P.ItemCategoriesUpdate);
    const parent = categories.find((candidate) => candidate.id === category.parentCategoryId);

    const dirty =
        name.trim() !== category.name ||
        orNull(description) !== category.description ||
        Number(sortOrder) !== category.sortOrder;

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        await submit(
            () =>
                updateCategory({
                    id: category.id,
                    name: name.trim(),
                    description: orNull(description),
                    sortOrder: Number(sortOrder),
                    version: category.version,
                }).unwrap(),
            'Saved.',
        );
    }

    return (
        <>
            <Panel
                title={category.name}
                description={`${category.categoryCode} · ${category.activeItemCount} active ${category.activeItemCount === 1 ? 'item' : 'items'}`}
                action={
                    <div className="flex flex-wrap items-center justify-end gap-3">
                        <StatusBadge status={category.status} />

                        {canEdit && (
                            <Button variant="secondary" size="sm" onClick={() => setMoving(true)}>
                                Move
                            </Button>
                        )}

                        <ActiveButton
                            name={category.name}
                            size="sm"
                            active={active}
                            canDeactivate={can(P.ItemCategoriesDeactivate)}
                            canReactivate={can(P.ItemCategoriesReactivate)}
                            busy={changing}
                            onChange={(next) =>
                                submit(
                                    () => setActive({ id: category.id, active: next }).unwrap(),
                                    next ? 'Category reactivated.' : 'Category deactivated.',
                                )
                            }
                        >
                            Items can no longer be put in it. This is refused while it has active items or active
                            categories below it.
                        </ActiveButton>
                    </div>
                }
            >
                <form onSubmit={onSubmit} className="space-y-5">
                    <FormError error={error} shown={['name']} onReload={onReload} />

                    <div className="grid gap-5 sm:grid-cols-[minmax(0,1fr)_10rem]">
                        <TextField
                            label="Name"
                            required
                            readOnly={!canEdit}
                            value={name}
                            onChange={(e) => setName(e.target.value)}
                            error={fieldError(error, 'name')}
                        />
                        <TextField
                            label="Sort order"
                            type="number"
                            required
                            readOnly={!canEdit}
                            value={sortOrder}
                            onChange={(e) => setSortOrder(e.target.value)}
                        />
                    </div>

                    <TextArea
                        label="Description"
                        readOnly={!canEdit}
                        value={description}
                        onChange={(e) => setDescription(e.target.value)}
                    />

                    <p className="text-sm text-slate-500">Parent category: {parent?.name ?? 'none (top level)'}</p>

                    {canEdit && (
                        <div className="flex justify-end">
                            <Button type="submit" loading={busy} disabled={!dirty}>
                                Save changes
                            </Button>
                        </div>
                    )}
                </form>
            </Panel>

            {moving && <MoveCategoryDialog category={category} categories={categories} onClose={() => setMoving(false)} />}
        </>
    );
}
