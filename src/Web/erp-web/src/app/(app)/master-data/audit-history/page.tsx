import { RequirePermission } from '@/components/auth/RequirePermission';
import { MasterDataAuditView } from '@/features/master-data/audit/MasterDataAuditView';
import { MasterDataPermissions } from '@/lib/permissions';

export default function AuditHistoryPage() {
    return (
        <RequirePermission permission={MasterDataPermissions.AuditView}>
            <MasterDataAuditView />
        </RequirePermission>
    );
}
