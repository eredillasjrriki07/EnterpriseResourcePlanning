import type { UnitProfile } from '@/lib/api/masterDataTypes';

export interface UnitForm {
    base: string;
    sales: string;
    purchase: string;
    others: string[]; // allowed besides the three above
}

export function toUnitForm(units: UnitProfile | null): UnitForm {
    return {
        base: units?.baseUomId ?? '',
        sales: units?.salesUomId ?? '',
        purchase: units?.purchaseUomId ?? '',
        others: units?.allowedUomIds ?? [],
    };
}

// The base, sales and purchase units are always allowed. Without a base unit, the item has no units.
export function toUnitProfile({ base, sales, purchase, others }: UnitForm): UnitProfile | null {
    if (!base) return null;

    return {
        baseUomId: base,
        salesUomId: sales || null,
        purchaseUomId: purchase || null,
        allowedUomIds: [...new Set([base, sales, purchase, ...others].filter(Boolean))],
    };
}
