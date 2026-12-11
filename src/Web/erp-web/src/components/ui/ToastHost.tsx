'use client';

import { useEffect } from 'react';
import { CircleAlert, CircleCheck, Info, X, type LucideIcon } from 'lucide-react';
import { useAppDispatch, useAppSelector } from '@/lib/store/hooks';
import { toastDismissed, type Toast, type ToastTone } from '@/lib/store/toastsSlice';

const icons: Record<ToastTone, { Icon: LucideIcon; color: string }> = {
    success: { Icon: CircleCheck, color: 'text-emerald-400' },
    error: { Icon: CircleAlert, color: 'text-red-400' },
    info: { Icon: Info, color: 'text-brand-200' },
};

function ToastItem({ toast }: { toast: Toast }) {
    const dispatch = useAppDispatch();
    const { Icon, color } = icons[toast.tone];

    // Errors stay a little longer, because they take longer to read
    useEffect(() => {
        const timer = setTimeout(() => dispatch(toastDismissed(toast.id)), toast.tone === 'error' ? 8000 : 5000);

        return () => clearTimeout(timer);
    }, [dispatch, toast.id, toast.tone]);

    return (
        <div className="pointer-events-auto flex items-start gap-3 rounded-lg bg-ink-900 p-4 text-sm text-white shadow-lg">
            <Icon className={`mt-0.5 h-5 w-5 shrink-0 ${color}`} aria-hidden="true" />

            <p className="min-w-0 flex-1">{toast.message}</p>

            <button
                type="button"
                aria-label="Dismiss"
                onClick={() => dispatch(toastDismissed(toast.id))}
                className="shrink-0 text-slate-400 hover:text-white"
            >
                <X className="h-4 w-4" aria-hidden="true" />
            </button>
        </div>
    );
}

export function ToastHost() {
    const toasts = useAppSelector((state) => state.toasts);

    return (
        <div
            aria-live="polite"
            className="pointer-events-none fixed bottom-4 right-4 z-50 flex w-[min(24rem,calc(100vw-2rem))] flex-col gap-2"
        >
            {toasts.map((toast) => (
                <ToastItem key={toast.id} toast={toast} />
            ))}
        </div>
    );
}