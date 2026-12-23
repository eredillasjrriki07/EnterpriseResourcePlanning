import { RequirePermission } from '@/components/auth/RequirePermission';
import { ItemsListView } from '@/features/master-data/items/ItemsListView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function ItemsPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.ItemsView}>
            <ItemsListView />
        </RequirePermission>
    );
}
