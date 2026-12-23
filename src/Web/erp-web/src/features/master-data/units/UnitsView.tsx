'use client';

import { useState } from 'react';
import { Plus } from 'lucide-react';
import { useGetUomClassesQuery } from '@/lib/api/unitsApi';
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
import { ClassPanel, UnitsPanel } from './ClassPanels';
import { ConversionsPanel } from './ConversionsPanel';
import { ClassDialog } from './UnitDialogs';

export function UnitsView() {
    const { can } = usePermissions();
    const { data, isLoading, isError, error, refetch } = useGetUomClassesQuery();
    const { selected, select } = useSelection(data);
    const [creating, setCreating] = useState(false);

    return (
        <>
            <PageHeader
                title="Units of measure"
                description="Units are grouped in classes. Units of one class convert to each other by their factors."
                action={
                    <div className="flex flex-wrap justify-end gap-3">
                        <ExportButton resource="units-of-measure" permission={P.UnitsOfMeasureExport} />
                        {can(P.UnitsOfMeasureCreate) && (
                            <Button onClick={() => setCreating(true)}>
                                <Plus className="h-4 w-4" aria-hidden="true" />
                                New class
                            </Button>
                        )}
                    </div>
                }
            />

            {isLoading && <Loading />}
            {isError && <LoadError what="The units" error={error} onRetry={refetch} />}

            {data && (
                <div className="space-y-6">
                    {selected ? (
                        <div className="grid grid-cols-1 items-start gap-6 lg:grid-cols-[18rem_minmax(0,1fr)]">
                            <SelectionList label="Unit classes" items={data} selectedId={selected.id} onSelect={select}>
                                {(uomClass) => (
                                    <>
                                        <span className="flex items-center gap-2">
                                            <span className="font-semibold">{uomClass.name}</span>
                                            {uomClass.status === 'Inactive' && <StatusBadge status="Inactive" />}
                                        </span>
                                        <span className="mt-0.5 block truncate text-sm text-slate-500">
                                            {uomClass.units.map((unit) => unit.code).join(', ')}
                                        </span>
                                    </>
                                )}
                            </SelectionList>

                            <div className="min-w-0 space-y-6">
                                <ClassPanel key={`${selected.id}-${selected.version}`} uomClass={selected} onReload={refetch} />
                                <UnitsPanel key={selected.id} uomClass={selected} />
                            </div>
                        </div>
                    ) : (
                        <PlaceholderPanel title="There are no units yet">
                            Create the first class, for example Count with the unit Piece.
                        </PlaceholderPanel>
                    )}

                    <ConversionsPanel />
                </div>
            )}

            {creating && (
                <ClassDialog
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
