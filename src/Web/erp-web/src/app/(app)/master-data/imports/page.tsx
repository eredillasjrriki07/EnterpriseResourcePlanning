import { RequirePermission } from '@/components/auth/RequirePermission';
import { ImportsListView } from '@/features/master-data/imports/ImportsListView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function ImportsPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ImportsView}>
            <ImportsListView />
        </RequirePermission>
    );
}
