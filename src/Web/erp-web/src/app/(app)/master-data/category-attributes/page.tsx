import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { AttributesView } from '@/features/master-data/categories/AttributesView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function CategoryAttributesPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ItemCategoriesView}>
            {/* The view reads the address, which Next.js requires to be inside a Suspense */}
            <Suspense>
                <AttributesView />
            </Suspense>
        </RequirePermission>
    );
}
