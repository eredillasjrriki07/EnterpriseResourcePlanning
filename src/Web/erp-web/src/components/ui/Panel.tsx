import type { ReactNode } from 'react';
import { Card } from './Card';

interface PanelProps {
    title: string;
    description?: string;
    action?: ReactNode; // on the right of the header
    flush?: boolean; // no padding in the body, for tables that run edge to edge
    children: ReactNode;
}

export function Panel({ title, description, action, flush = false, children }: PanelProps) {
    return (
        <Card>
            <div className="flex items-start justify-between gap-4 border-b border-line px-6 py-4">
                <div className="min-w-0">
                    <h2 className="text-lg font-bold text-ink-900">{title}</h2>
                    {description && <p className="mt-0.5 text-sm text-slate-500">{description}</p>}
                </div>

                {action && <div className="shrink-0">{action}</div>}
            </div>

            <div className={flush ? '' : 'p-6'}>{children}</div>
        </Card>
    );
}