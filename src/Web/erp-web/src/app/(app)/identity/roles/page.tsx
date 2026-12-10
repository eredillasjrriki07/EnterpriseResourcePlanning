import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { RolesView } from '@/features/roles/RolesView';
import { Permissions } from '@/lib/permissions';

export default function RolesPage() {
    return (
        <RequirePermission permission={Permissions.RolesView}>
            {/* The view reads the address (?role=), which Next.js requires to be inside a Suspense */}
            <Suspense>
                <RolesView />
            </Suspense>
        </RequirePermission>
    );
}