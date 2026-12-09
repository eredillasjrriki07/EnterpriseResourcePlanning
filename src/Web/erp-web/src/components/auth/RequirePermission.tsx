'use client';

import type { ReactNode } from 'react';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { Alert } from '@/components/ui/Alert';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Spinner } from '@/components/ui/Spinner';

export function RequirePermission({ permission, children }: { permission: string; children: ReactNode }) {
    const { isLoading, isError, can, refetch } = usePermissions();

    if (isLoading) {
        return (
            <div className="flex justify-center py-20 text-brand-700">
                <Spinner className="h-7 w-7" />
            </div>
        );
    }

    if (isError) {
        return (
            <Alert
                tone="error"
                title="Your access could not be loaded."
                action={
                    <button type="button" onClick={() => refetch()} className="font-semibold underline">
                        Try again
                    </button>
                }
            />
        );
    }

    if (!can(permission)) {
        return (
            <PlaceholderPanel title="You don't have access to this page">
                Ask an administrator to give you a role that includes it.
            </PlaceholderPanel>
        );
    }

    return <>{children}</>;
}