'use client';

import { useEffect, useId, useRef, type FormEvent, type ReactNode } from 'react';
import { Button } from './Button';

interface FormDialogProps {
    title: string;
    submitLabel: string;
    loading?: boolean;
    disabled?: boolean; // the submit button only
    onSubmit: () => void;
    onClose: () => void;
    children: ReactNode;
}

// A form in a window, with the look of ConfirmDialog. Show it with {open && <FormDialog ... />}, so
// every visit starts with fresh fields.
export function FormDialog({
    title,
    submitLabel,
    loading = false,
    disabled = false,
    onSubmit,
    onClose,
    children,
}: FormDialogProps) {
    const ref = useRef<HTMLDialogElement>(null);
    const titleId = useId();

    useEffect(() => {
        const dialog = ref.current;

        if (dialog && !dialog.open) dialog.showModal();

        return () => dialog?.close();
    }, []);

    function submit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        event.stopPropagation();
        onSubmit();
    }

    return (
        <dialog
            ref={ref}
            aria-labelledby={titleId}
            // The person pressed Escape. The parent removes the window, unless something is being saved.
            onCancel={(event) => {
                event.preventDefault();
                if (!loading) onClose();
            }}
            className="m-auto w-full max-w-xl rounded-xl border border-line p-0 text-ink-900 shadow-xl backdrop:bg-ink-900/50"
        >
            <form onSubmit={submit}>
                <div className="p-6">
                    <h2 id={titleId} className="text-lg font-bold">
                        {title}
                    </h2>
                    <div className="mt-5 space-y-5">{children}</div>
                </div>

                <div className="flex justify-end gap-3 border-t border-line px-6 py-4">
                    <Button variant="secondary" onClick={onClose} disabled={loading}>
                        Cancel
                    </Button>
                    <Button type="submit" loading={loading} disabled={disabled}>
                        {submitLabel}
                    </Button>
                </div>
            </form>
        </dialog>
    );
}
