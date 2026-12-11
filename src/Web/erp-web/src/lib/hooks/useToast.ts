'use client';

import { useMemo } from 'react';
import { toastAdded } from '@/lib/store/toastsSlice';
import { useAppDispatch } from '@/lib/store/hooks';

// const toast = useToast();  ...  toast.success('Saved.');
export function useToast() {
    const dispatch = useAppDispatch();

    return useMemo(
        () => ({
            success: (message: string) => dispatch(toastAdded('success', message)),
            error: (message: string) => dispatch(toastAdded('error', message)),
            info: (message: string) => dispatch(toastAdded('info', message)),
        }),
        [dispatch],
    );
}