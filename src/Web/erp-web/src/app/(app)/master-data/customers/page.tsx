import { RequirePermission } from '@/components/auth/RequirePermission';
import { PartnersListView } from '@/features/master-data/partners/PartnersListView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function CustomersPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.CustomersView}>
            <PartnersListView kind="customers" />
        </RequirePermission>
    );
}
