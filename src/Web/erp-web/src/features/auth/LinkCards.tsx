import type { ReactNode } from 'react';
import { Card } from '@/components/ui/Card';
import { Spinner } from '@/components/ui/Spinner';

export function CheckingLinkCard() {
    return (
        <Card className="w-full max-w-md p-8">
            <div role="status" className="flex items-center gap-3 text-slate-600">
                <Spinner className="h-5 w-5 text-brand-700" />
                <span>Checking your link…</span>
            </div>
        </Card>
    );
}

interface InvalidLinkCardProps {
    title: string;
    children: ReactNode;
    action: ReactNode; // the button that shows the way forward
}

export function InvalidLinkCard({ title, children, action }: InvalidLinkCardProps) {
    return (
        <Card className="w-full max-w-md p-8">
            <h1 className="text-2xl font-bold tracking-tight">{title}</h1>
            <p className="mt-3 text-slate-600">{children}</p>
            <div className="mt-6">{action}</div>
        </Card>
    );
}