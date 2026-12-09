import { RequirePermission } from '@/components/auth/RequirePermission';
import { PageHeader } from '@/components/layout/PageHeader';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Permissions } from '@/lib/permissions';

export default function UsersPage() {
    return (
        <RequirePermission permission={Permissions.UsersView}>
            <PageHeader title="Users" description="Invite people, manage their roles, and deactivate access." />
            <PlaceholderPanel title="Built in Part 3">
                The user list, the invitation form and the user detail page go here.
            </PlaceholderPanel>
        </RequirePermission>
    );
}