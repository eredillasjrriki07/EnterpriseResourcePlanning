'use client';

import { skipToken } from '@reduxjs/toolkit/query';
import { useMemo, useState } from 'react';
import { Plus } from 'lucide-react';
import { useGetCategoryQuery, useGetCategoryTreeQuery } from '@/lib/api/categoriesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Button } from '@/components/ui/Button';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { ExportButton } from '../shared/ExportButton';
import { LoadError, Loading } from '../shared/Loading';
import { SelectionList } from '../shared/SelectionList';
import { StatusBadge } from '../shared/StatusBadge';
import { useSelection } from '../shared/useSelection';
import { NewCategoryDialog } from './CategoryDialogs';
import { CategoryPanel } from './CategoryPanel';
import { flatten } from './tree';

export function CategoriesView() {
    const { can } = usePermissions();
    const { data: tree, isLoading, isError, error, refetch } = useGetCategoryTreeQuery();
    const categories = useMemo(() => tree && flatten(tree), [tree]);
    const { selected, select } = useSelection(categories);

    // currentData is empty while another category loads, so the form never shows the previous one
    const category = useGetCategoryQuery(selected?.id ?? skipToken);
    const [creating, setCreating] = useState(false);

    return (
        <>
            <PageHeader
                title="Item categories"
                description="A tree of categories. A category decides which attributes its items have."
                action={
                    <div className="flex flex-wrap justify-end gap-3">
                        <ExportButton resource="item-categories" permission={P.ItemCategoriesExport} />
                        {can(P.ItemCategoriesCreate) && (
                            <Button onClick={() => setCreating(true)}>
                                <Plus className="h-4 w-4" aria-hidden="true" />
                                New category
                            </Button>
                        )}
                    </div>
                }
            />

            {isLoading && <Loading />}
            {isError && <LoadError what="The categories" error={error} onRetry={refetch} />}

            {categories &&
                (selected ? (
                    <div className="grid grid-cols-1 items-start gap-6 lg:grid-cols-[20rem_minmax(0,1fr)]">
                        <SelectionList
                            label="Item categories"
                            items={categories}
                            selectedId={selected.id}
                            onSelect={select}
                            depthOf={(node) => node.depth}
                        >
                            {(node) => (
                                <>
                                    <span className="flex items-center gap-2">
                                        <span className="min-w-0 truncate font-semibold">{node.name}</span>
                                        {node.status === 'Inactive' && <StatusBadge status="Inactive" />}
                                    </span>
                                    <span className="mt-0.5 block text-sm text-slate-500">{node.categoryCode}</span>
                                </>
                            )}
                        </SelectionList>

                        <div className="min-w-0">
                            {category.currentData ? (
                                <CategoryPanel
                                    key={`${category.currentData.id}-${category.currentData.version}`}
                                    category={category.currentData}
                                    categories={categories}
                                    onReload={category.refetch}
                                />
                            ) : category.isError ? (
                                <LoadError what="The category" error={category.error} onRetry={category.refetch} />
                            ) : (
                                <Loading />
                            )}
                        </div>
                    </div>
                ) : (
                    <PlaceholderPanel title="There are no categories yet">
                        Create the first one with the New category button.
                    </PlaceholderPanel>
                ))}

            {creating && (
                <NewCategoryDialog
                    categories={categories ?? []}
                    parentId={selected?.status === 'Active' ? selected.id : null}
                    onClose={() => setCreating(false)}
                    onCreated={(id) => {
                        setCreating(false);
                        select(id);
                    }}
                />
            )}
        </>
    );
}
