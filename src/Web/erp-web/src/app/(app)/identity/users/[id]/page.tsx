import { Suspense } from 'react';
import { RequirePermission } from '@/components/auth/RequirePermission';
import { UserDetailView } from '@/features/users/UserDetailView';
import { Permissions } from '@/lib/permissions';

export default function UserDetailPage() {
    return (
        <RequirePermission permission={Permissions.UsersView}>
            {/* The view reads the address (?invited=1), which Next.js requires to be inside a Suspense */}
            <Suspense>
                <UserDetailView />
            </Suspense>
        </RequirePermission>
    );
}