import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { FreshOnVisit } from '@/components/providers/FreshOnVisit';
import { NewPartnerView } from '@/features/master-data/partners/NewPartnerView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function NewPartnerPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.BusinessPartnersCreate}>
            {/* FreshOnVisit: the form starts empty every time. Suspense: Next.js requires it to read the address */}
            <Suspense>
                <FreshOnVisit>
                    <NewPartnerView />
                </FreshOnVisit>
            </Suspense>
        </RequirePermission>
    );
}
