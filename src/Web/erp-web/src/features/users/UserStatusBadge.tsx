import type { UserStatus } from '@/lib/api/types';
import { Badge } from '@/components/ui/Badge';

export function UserStatusBadge({ status }: { status: UserStatus }) {
    const tone = status === 'Active' ? 'green' : status === 'Invited' ? 'amber' : 'gray';

    return <Badge tone={tone}>{status}</Badge>;
}