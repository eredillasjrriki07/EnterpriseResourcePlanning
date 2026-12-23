import { Badge } from '@/components/ui/Badge';

// Active, enabled: green. Everything that is over or switched off: gray.
export function StatusBadge({ status }: { status: string }) {
    return <Badge tone={status === 'Active' || status === 'Enabled' ? 'green' : 'gray'}>{status}</Badge>;
}
