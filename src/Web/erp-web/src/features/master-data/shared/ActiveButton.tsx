'use client';

import { useState, type ReactNode } from 'react';
import { Button } from '@/components/ui/Button';
import { ConfirmDialog } from '@/components/ui/ConfirmDialog';

interface ActiveButtonProps {
    name: string;
    active: boolean;
    canDeactivate: boolean;
    canReactivate: boolean;
    busy: boolean;
    size?: 'md' | 'sm';
    onChange: (active: boolean) => Promise<unknown>;
    children: ReactNode; // what deactivating means
}

// "Deactivate" asks first. "Reactivate" does it at once.
export function ActiveButton({
    name,
    active,
    canDeactivate,
    canReactivate,
    busy,
    size = 'md',
    onChange,
    children,
}: ActiveButtonProps) {
    const [confirming, setConfirming] = useState(false);

    if (!active) {
        return canReactivate ? (
            <Button variant="secondary" size={size} loading={busy} aria-label={`Reactivate ${name}`} onClick={() => onChange(true)}>
                Reactivate
            </Button>
        ) : null;
    }

    if (!canDeactivate) return null;

    return (
        <>
            <Button variant="danger" size={size} aria-label={`Deactivate ${name}`} onClick={() => setConfirming(true)}>
                Deactivate
            </Button>

            <ConfirmDialog
                open={confirming}
                title={`Deactivate ${name}?`}
                confirmLabel="Deactivate"
                tone="danger"
                loading={busy}
                onConfirm={async () => {
                    await onChange(false);
                    setConfirming(false);
                }}
                onCancel={() => setConfirming(false)}
            >
                {children}
            </ConfirmDialog>
        </>
    );
}
