'use client';

import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { identityNav } from '@/features/identity/nav';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Spinner } from '@/components/ui/Spinner';

export default function IdentityIndexPage() {
    const router = useRouter();
    const { isLoading, can } = usePermissions();

    const target = identityNav.find((item) => can(item.permission));

    useEffect(() => {
        if (!isLoading && target) {
            router.replace(target.href);
        }
    }, [isLoading, target, router]);

    if (isLoading || target) {
        return (
            <div className="flex justify-center py-20 text-brand-700">
                <Spinner className="h-7 w-7" />
            </div>
        );
    }

    return (
        <PlaceholderPanel title="You don't have access to any page in this module">
            Ask an administrator to give you a role that includes one.
        </PlaceholderPanel>
    );
}