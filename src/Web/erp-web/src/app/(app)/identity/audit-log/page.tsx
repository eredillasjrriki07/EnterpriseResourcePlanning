import { RequirePermission } from '@/components/auth/RequirePermission';
import { PageHeader } from '@/components/layout/PageHeader';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Permissions } from '@/lib/permissions';

export default function AuditLogPage() {
    return (
        <RequirePermission permission={Permissions.AuditView}>
            <PageHeader
                title="Audit log"
                description="A record of security events: sign-ins, role changes, credential changes and denied requests. Entries cannot be edited or deleted, and never contain passwords or tokens."
            />
            <PlaceholderPanel title="Built in Part 5">The audit log and its detail panel go here.</PlaceholderPanel>
        </RequirePermission>
    );
}