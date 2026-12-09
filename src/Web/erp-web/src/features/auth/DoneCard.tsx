import type { ReactNode } from 'react';
import { ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';

export function DoneCard({ title, children }: { title: string; children: ReactNode }) {
    return (
        <Card className="w-full max-w-md p-8">
            <h1 className="text-2xl font-bold tracking-tight">{title}</h1>
            <p className="mt-3 text-slate-600">{children}</p>

            <div className="mt-6">
                <ButtonLink href="/login" fullWidth>
                    Sign in
                </ButtonLink>
            </div>
        </Card>
    );
}