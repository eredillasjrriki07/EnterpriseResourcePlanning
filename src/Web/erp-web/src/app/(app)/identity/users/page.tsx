import { RequirePermission } from '@/components/auth/RequirePermission';
import { UsersListView } from '@/features/users/UsersListView';
import { Permissions } from '@/lib/permissions';

export default function UsersPage() {
    return (
        <RequirePermission permission={Permissions.UsersView}>
            <UsersListView />
        </RequirePermission>
    );
}