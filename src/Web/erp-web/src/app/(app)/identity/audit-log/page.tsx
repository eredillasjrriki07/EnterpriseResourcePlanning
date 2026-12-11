import { RequirePermission } from '@/components/auth/RequirePermission';
import { PageHeader } from '@/components/layout/PageHeader';
import { AuditLogView } from '@/features/audit/AuditLogView';
import { Permissions } from '@/lib/permissions';

export default function AuditLogPage() {
    return (
        <RequirePermission permission={Permissions.AuditView}>
            <PageHeader
                title="Audit log"
                description="A record of security events: sign-ins, role changes, credential changes and denied requests. Entries cannot be edited or deleted, and never contain passwords or tokens."
            />

            <AuditLogView />
        </RequirePermission>
    );
}