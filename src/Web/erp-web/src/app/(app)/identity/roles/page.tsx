import { RequirePermission } from '@/components/auth/RequirePermission';
import { PageHeader } from '@/components/layout/PageHeader';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Permissions } from '@/lib/permissions';

export default function RolesPage() {
    return (
        <RequirePermission permission={Permissions.RolesView}>
            <PageHeader
                title="Roles"
                description="A role is a named set of permissions. Assign roles to users to grant access."
            />
            <PlaceholderPanel title="Built in Part 4">The role list and the permission editor go here.</PlaceholderPanel>
        </RequirePermission>
    );
}