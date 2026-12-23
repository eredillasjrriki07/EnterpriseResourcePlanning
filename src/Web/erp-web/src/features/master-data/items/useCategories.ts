'use client';

import { useMemo } from 'react';
import { useGetAttributesQuery, useGetCategoryTreeQuery } from '@/lib/api/categoriesApi';
import type { AttributeDefinition } from '@/lib/api/masterDataTypes';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions } from '@/lib/permissions';
import { attributesFor, flatten } from '../categories/tree';

const none: AttributeDefinition[] = [];

// The categories and attributes, for the item screens. Empty without the permission to see them.
export function useCategories() {
    const { can } = usePermissions();
    const allowed = can(MasterDataPermissions.ItemCategoriesView);

    const { data: tree } = useGetCategoryTreeQuery(undefined, { skip: !allowed });
    const { data: definitions = none } = useGetAttributesQuery(undefined, { skip: !allowed });
    const categories = useMemo(() => flatten(tree ?? []), [tree]);

    return {
        allowed,
        categories,
        attributesOf: (categoryId: string) => attributesFor(definitions, categories, categoryId || null),
    };
}
