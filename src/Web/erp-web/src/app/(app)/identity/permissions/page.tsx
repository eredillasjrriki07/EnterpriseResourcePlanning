import { RequirePermission } from '@/components/auth/RequirePermission';
import { PageHeader } from '@/components/layout/PageHeader';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Permissions } from '@/lib/permissions';

export default function PermissionsPage() {
    return (
        <RequirePermission permission={Permissions.PermissionsView}>
            <PageHeader
                title="Permission catalog"
                description="Every permission a module has registered. The catalog is defined in code and synced at startup, so it is read-only here."
            />
            <PlaceholderPanel title="Built in Part 4">The permission catalog goes here.</PlaceholderPanel>
        </RequirePermission>
    );
}