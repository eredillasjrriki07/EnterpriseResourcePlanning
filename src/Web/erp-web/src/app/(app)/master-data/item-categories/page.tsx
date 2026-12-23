import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { CategoriesView } from '@/features/master-data/categories/CategoriesView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function ItemCategoriesPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ItemCategoriesView}>
            {/* The view reads the address, which Next.js requires to be inside a Suspense */}
            <Suspense>
                <CategoriesView />
            </Suspense>
        </RequirePermission>
    );
}
