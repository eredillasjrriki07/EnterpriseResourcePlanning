import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { PartnerDetailView } from '@/features/master-data/partners/PartnerDetailView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function PartnerPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.BusinessPartnersView}>
            {/* The view reads the address, which Next.js requires to be inside a Suspense */}
            <Suspense>
                <PartnerDetailView />
            </Suspense>
        </RequirePermission>
    );
}
