import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { FreshOnVisit } from '@/components/providers/FreshOnVisit';
import { NewItemView } from '@/features/master-data/items/NewItemView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function NewItemPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ItemsCreate}>
            {/* FreshOnVisit: the form starts empty every time. Suspense: Next.js requires it to read the address */}
            <Suspense>
                <FreshOnVisit>
                    <NewItemView />
                </FreshOnVisit>
            </Suspense>
        </RequirePermission>
    );
}
