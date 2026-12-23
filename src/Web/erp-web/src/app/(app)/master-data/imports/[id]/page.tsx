import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { ImportDetailView } from '@/features/master-data/imports/ImportDetailView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function ImportPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ImportsView}>
            {/* The view reads the address, which Next.js requires to be inside a Suspense */}
            <Suspense>
                <ImportDetailView />
            </Suspense>
        </RequirePermission>
    );
}
