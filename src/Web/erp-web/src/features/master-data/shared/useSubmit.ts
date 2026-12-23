'use client';

import { useState } from 'react';
import { toApiError, type ApiError } from '@/lib/api/errors';
import { useToast } from '@/lib/hooks/useToast';

// Runs one save at a time, and keeps its error for the form.
// const { submit, busy, error } = useSubmit();  if (await submit(() => save(...).unwrap(), 'Saved.')) onClose();
export function useSubmit() {
    const toast = useToast();
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState<ApiError | null>(null);

    async function submit(action: () => Promise<unknown>, success?: string): Promise<boolean> {
        setBusy(true);
        setError(null);

        try {
            await action();
            if (success) toast.success(success);
            return true;
        } catch (err) {
            setError(toApiError(err));
            return false;
        } finally {
            setBusy(false);
        }
    }

    return { submit, busy, error, clearError: () => setError(null) };
}
