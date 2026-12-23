import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { UnitsView } from '@/features/master-data/units/UnitsView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function UnitsOfMeasurePage() {
    return (
        <RequirePermission permission={MasterDataPermissions.UnitsOfMeasureView}>
            {/* The view reads the address, which Next.js requires to be inside a Suspense */}
            <Suspense>
                <UnitsView />
            </Suspense>
        </RequirePermission>
    );
}
