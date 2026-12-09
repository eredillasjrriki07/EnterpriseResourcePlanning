'use client';

import { useEffect, type ReactNode } from 'react';
import { usePathname, useRouter } from 'next/navigation';
import { useAppSelector } from '@/lib/store/hooks';
import { FullScreenSpinner } from '@/components/ui/Spinner';

interface AuthGuardProps {
    children: ReactNode;
    // True only for the change-password page itself
    allowWhenPasswordChangeRequired?: boolean;
}

export function AuthGuard({ children, allowWhenPasswordChangeRequired = false }: AuthGuardProps) {
    const router = useRouter();
    const pathname = usePathname();
    const status = useAppSelector((state) => state.auth.status);
    const mustChangePassword = useAppSelector((state) => state.auth.mustChangePassword);

    const needsPasswordChange = mustChangePassword && !allowWhenPasswordChangeRequired;

    useEffect(() => {
        if (status === 'anonymous') {
            router.replace(`/login?next=${encodeURIComponent(pathname)}`);
        } else if (status === 'authenticated' && needsPasswordChange) {
            router.replace('/change-password');
        }
    }, [status, needsPasswordChange, pathname, router]);

    if (status !== 'authenticated' || needsPasswordChange) {
        return <FullScreenSpinner />;
    }

    return <>{children}</>;
}