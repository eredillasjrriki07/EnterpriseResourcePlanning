import { RequirePermission } from '@/components/auth/RequirePermission';
import { InviteUserView } from '@/features/users/InviteUserView';
import { Permissions } from '@/lib/permissions';

export default function InviteUserPage() {
    return (
        <RequirePermission permission={Permissions.UsersInvite}>
            <InviteUserView />
        </RequirePermission>
    );
}