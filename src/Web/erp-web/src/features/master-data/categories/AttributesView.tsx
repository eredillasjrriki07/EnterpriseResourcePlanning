'use client';

import { useMemo, useState } from 'react';
import { Plus } from 'lucide-react';
import { useGetAttributesQuery, useGetCategoryTreeQuery } from '@/lib/api/categoriesApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Button } from '@/components/ui/Button';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { LoadError, Loading } from '../shared/Loading';
import { SelectionList } from '../shared/SelectionList';
import { StatusBadge } from '../shared/StatusBadge';
import { label } from '../shared/text';
import { useSelection } from '../shared/useSelection';
import { NewAttributeDialog } from './AttributeDialogs';
import { AttributePanel } from './AttributePanel';
import { flatten } from './tree';

export function AttributesView() {
    const { can } = usePermissions();
    const { data, isLoading, isError, error, refetch } = useGetAttributesQuery();
    const { data: tree } = useGetCategoryTreeQuery();
    const categories = useMemo(() => flatten(tree ?? []), [tree]);
    const { selected, select } = useSelection(data);
    const [creating, setCreating] = useState(false);

    return (
        <>
            <PageHeader
                title="Attributes"
                description="Extra fields of items, such as Color or Voltage, for some categories or for all of them."
                action={
                    can(P.ItemCategoriesCreate) && (
                        <Button onClick={() => setCreating(true)}>
                            <Plus className="h-4 w-4" aria-hidden="true" />
                            New attribute
                        </Button>
                    )
                }
            />

            {isLoading && <Loading />}
            {isError && <LoadError what="The attributes" error={error} onRetry={refetch} />}

            {data &&
                (selected ? (
                    <div className="grid grid-cols-1 items-start gap-6 lg:grid-cols-[18rem_minmax(0,1fr)]">
                        <SelectionList label="Attributes" items={data} selectedId={selected.id} onSelect={select}>
                            {(attribute) => (
                                <>
                                    <span className="flex items-center gap-2">
                                        <span className="min-w-0 truncate font-semibold">{attribute.label}</span>
                                        {attribute.status === 'Inactive' && <StatusBadge status="Inactive" />}
                                    </span>
                                    <span className="mt-0.5 block text-sm text-slate-500">
                                        {label(attribute.dataType)}
                                        {attribute.isRequired && ' · Required'}
                                    </span>
                                </>
                            )}
                        </SelectionList>

                        <div className="min-w-0">
                            <AttributePanel
                                key={`${selected.id}-${selected.version}`}
                                attribute={selected}
                                categories={categories}
                                onReload={refetch}
                            />
                        </div>
                    </div>
                ) : (
                    <PlaceholderPanel title="There are no attributes yet">
                        Create the first one with the New attribute button.
                    </PlaceholderPanel>
                ))}

            {creating && (
                <NewAttributeDialog
                    categories={categories}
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
