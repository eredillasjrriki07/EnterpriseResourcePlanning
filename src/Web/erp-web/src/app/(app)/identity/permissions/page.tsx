import { RequirePermission } from '@/components/auth/RequirePermission';
import { PageHeader } from '@/components/layout/PageHeader';
import { PermissionCatalogView } from '@/features/permissions/PermissionCatalogView';
import { Permissions } from '@/lib/permissions';

export default function PermissionsPage() {
    return (
        <RequirePermission permission={Permissions.PermissionsView}>
            <PageHeader
                title="Permission catalog"
                description="Every permission a module has registered. The catalog is defined in code and synced at startup, so it is read-only here."
            />

            <PermissionCatalogView />

            <p className="mt-4 max-w-3xl text-sm text-slate-500">
                Permission codes follow <code className="font-mono text-slate-700">module.resource.action</code>.
                Other modules add their own codes here when they are installed.
            </p>
        </RequirePermission>
    );
}