'use client';

import { useEffect, useRef, type ReactNode } from 'react';
import { Button } from './Button';

interface ConfirmDialogProps {
    open: boolean;
    title: string;
    children: ReactNode;
    confirmLabel: string;
    tone?: 'primary' | 'danger';
    loading?: boolean;
    onConfirm: () => void;
    onCancel: () => void;
}

export function ConfirmDialog({
    open,
    title,
    children,
    confirmLabel,
    tone = 'primary',
    loading = false,
    onConfirm,
    onCancel,
}: ConfirmDialogProps) {
    const ref = useRef<HTMLDialogElement>(null);

    useEffect(() => {
        const dialog = ref.current;

        if (!dialog) return;

        if (open && !dialog.open) dialog.showModal();
        if (!open && dialog.open) dialog.close();
    }, [open]);

    return (
        // onClose also runs when the person presses Escape
        <dialog
            ref={ref}
            onClose={onCancel}
            className="m-auto w-full max-w-md rounded-xl border border-line p-0 text-ink-900 shadow-xl backdrop:bg-ink-900/50"
        >
            <div className="p-6">
                <h2 className="text-lg font-bold">{title}</h2>
                <div className="mt-2 text-sm text-slate-600">{children}</div>
            </div>

            <div className="flex justify-end gap-3 border-t border-line px-6 py-4">
                <Button variant="secondary" onClick={onCancel} disabled={loading}>
                    Cancel
                </Button>
                <Button variant={tone === 'danger' ? 'dangerSolid' : 'primary'} onClick={onConfirm} loading={loading}>
                    {confirmLabel}
                </Button>
            </div>
        </dialog>
    );
}