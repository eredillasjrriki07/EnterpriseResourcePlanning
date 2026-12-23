import { RequirePermission } from '@/components/auth/RequirePermission';
import { PartnersListView } from '@/features/master-data/partners/PartnersListView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function BusinessPartnersPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.BusinessPartnersView}>
            <PartnersListView kind="business-partners" />
        </RequirePermission>
    );
}
