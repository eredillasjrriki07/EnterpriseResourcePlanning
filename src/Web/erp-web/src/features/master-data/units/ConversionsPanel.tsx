'use client';

import { useState } from 'react';
import type { UomConversion } from '@/lib/api/masterDataTypes';
import { useGetUomConversionsQuery } from '@/lib/api/unitsApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Button } from '@/components/ui/Button';
import { CollectionPanel } from '../shared/CollectionPanel';
import { LoadError } from '../shared/Loading';
import { StatusBadge } from '../shared/StatusBadge';
import { formatFactor, formatPeriod } from '../shared/text';
import { ConversionDialog, RetireDialog } from './UnitDialogs';

export function ConversionsPanel() {
    const { can } = usePermissions();
    const { data, isError, error, refetch } = useGetUomConversionsQuery();
    const [adding, setAdding] = useState(false);
    const [retiring, setRetiring] = useState<UomConversion | null>(null);

    if (isError) return <LoadError what="The conversions" error={error} onRetry={refetch} />;
    if (!data) return null;

    return (
        <>
            <CollectionPanel
                title="Conversions"
                description="Between units of different classes with the same dimension, for a period of time."
                rows={data}
                empty="There are no conversions. Units of the same class convert by their factors."
                nameOf={(row) => `${row.fromUomCode} to ${row.toUomCode}`}
                addLabel="New conversion"
                onAdd={can(P.UnitsOfMeasureCreate) ? () => setAdding(true) : undefined}
                columns={[
                    {
                        header: 'Conversion',
                        cell: (row) => (
                            <span className="font-semibold">
                                1 {row.fromUomCode} = {formatFactor(row.numerator, row.denominator)} {row.toUomCode}
                            </span>
                        ),
                    },
                    { header: 'Period', cell: (row) => formatPeriod(row.effectiveFrom, row.effectiveTo) },
                    { header: 'Status', cell: (row) => <StatusBadge status={row.status} /> },
                ]}
                rowAction={(row) =>
                    row.status === 'Active' &&
                    can(P.UnitsOfMeasureUpdate) && (
                        <Button
                            variant="secondary"
                            size="sm"
                            aria-label={`Retire ${row.fromUomCode} to ${row.toUomCode}`}
                            onClick={() => setRetiring(row)}
                        >
                            Retire
                        </Button>
                    )
                }
            />

            {adding && <ConversionDialog onClose={() => setAdding(false)} />}
            {retiring && <RetireDialog conversion={retiring} onClose={() => setRetiring(null)} />}
        </>
    );
}
