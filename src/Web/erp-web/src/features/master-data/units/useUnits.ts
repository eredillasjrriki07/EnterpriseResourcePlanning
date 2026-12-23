'use client';

import { useMemo } from 'react';
import type { Unit, UomClass } from '@/lib/api/masterDataTypes';
import { useGetUomClassesQuery } from '@/lib/api/unitsApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions } from '@/lib/permissions';

const none: UomClass[] = [];

// The units, for the screens that let someone pick one or show the name of one
export function useUnits() {
    const { can } = usePermissions();
    const allowed = can(MasterDataPermissions.UnitsOfMeasureView);
    const { data: classes = none } = useGetUomClassesQuery(undefined, { skip: !allowed });

    const byId = useMemo(
        () => new Map<string, Unit>(classes.flatMap((uomClass) => uomClass.units.map((unit) => [unit.id, unit]))),
        [classes],
    );

    return {
        allowed,
        classes,
        codeOf: (id: string | null | undefined) => (id ? (byId.get(id)?.code ?? 'Unknown unit') : '—'),
    };
}
