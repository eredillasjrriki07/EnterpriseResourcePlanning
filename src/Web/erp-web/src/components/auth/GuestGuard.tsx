'use client';

import { useEffect, type ReactNode } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { safeNextPath } from '@/lib/navigation';
import { useAppSelector } from '@/lib/store/hooks';
import { FullScreenSpinner } from '@/components/ui/Spinner';

export function GuestGuard({ children }: { children: ReactNode }) {
    const router = useRouter();
    const searchParams = useSearchParams();
    const status = useAppSelector((state) => state.auth.status);

    useEffect(() => {
        if (status === 'authenticated') {
            router.replace(safeNextPath(searchParams.get('next')));
        }
    }, [status, router, searchParams]);

    if (status === 'authenticated') {
        return <FullScreenSpinner />;
    }

    return <>{children}</>;
}