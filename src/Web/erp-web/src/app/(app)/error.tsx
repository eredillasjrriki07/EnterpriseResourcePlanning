'use client';

import { useEffect } from 'react';
import { Button, ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';

export default function AppError({
    error,
    reset,
}: {
    error: Error & { digest?: string };
    reset: () => void;
}) {
    useEffect(() => {
        console.error(error);
    }, [error]);

    return (
        <main className="min-w-0 flex-1 px-4 py-10 sm:px-8">
            <Card className="mx-auto max-w-lg p-8 text-center">
                <h1 className="text-2xl font-bold tracking-tight">Something went wrong</h1>
                <p className="mt-2 text-slate-500">
                    This page could not be shown. You can try again, or go back to Home.
                </p>

                {error.digest && <p className="mt-3 font-mono text-xs text-slate-400">Reference: {error.digest}</p>}

                <div className="mt-6 flex justify-center gap-3">
                    <Button onClick={reset}>Try again</Button>
                    <ButtonLink href="/" variant="secondary">
                        Go to Home
                    </ButtonLink>
                </div>
            </Card>
        </main>
    );
}