import { RequirePermission } from '@/components/auth/RequirePermission';
import { PartnersListView } from '@/features/master-data/partners/PartnersListView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function SuppliersPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.SuppliersView}>
            <PartnersListView kind="suppliers" />
        </RequirePermission>
    );
}
