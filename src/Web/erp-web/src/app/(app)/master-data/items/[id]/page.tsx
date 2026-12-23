import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { ItemDetailView } from '@/features/master-data/items/ItemDetailView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function ItemPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ItemsView}>
            {/* The view reads the address, which Next.js requires to be inside a Suspense */}
            <Suspense>
                <ItemDetailView />
            </Suspense>
        </RequirePermission>
    );
}
