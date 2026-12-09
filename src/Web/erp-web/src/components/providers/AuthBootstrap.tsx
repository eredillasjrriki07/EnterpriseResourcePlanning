'use client';

import { useEffect, type ReactNode } from 'react';
import { refreshSession, toAuthTokens } from '@/lib/api/refresh';
import { signedOut, tokensReceived } from '@/lib/store/authSlice';
import { useAppDispatch, useAppSelector } from '@/lib/store/hooks';
import { FullScreenSpinner } from '@/components/ui/Spinner';

export function AuthBootstrap({ children }: { children: ReactNode }) {
    const dispatch = useAppDispatch();
    const status = useAppSelector((state) => state.auth.status);

    useEffect(() => {
        if (status !== 'unknown') {
            return;
        }

        refreshSession().then((result) => {
            if (result.ok) {
                dispatch(tokensReceived(toAuthTokens(result.tokens)));
            } else {
                dispatch(signedOut()); // no cookie, an expired one, or the API can't be reached: show the login page
            }
        });
    }, [status, dispatch]);

    if (status === 'unknown') {
        return <FullScreenSpinner />;
    }

    return <>{children}</>;
}