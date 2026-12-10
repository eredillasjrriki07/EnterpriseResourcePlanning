import type { ReactNode } from 'react';
import { Breadcrumb, type Crumb } from './Breadcrumb';

interface PageHeaderProps {
    title: string;
    description?: string;
    breadcrumb?: Crumb[];
    action?: ReactNode;
}

export function PageHeader({ title, description, breadcrumb, action }: PageHeaderProps) {
    return (
        <header className="mb-6">
            {breadcrumb && <Breadcrumb items={breadcrumb} />}

            <div className="flex items-start justify-between gap-4">
                <div className="min-w-0">
                    <h1 className="text-3xl font-bold tracking-tight text-ink-900">{title}</h1>
                    {description && <p className="mt-1 max-w-3xl text-slate-500">{description}</p>}
                </div>

                {action && <div className="shrink-0">{action}</div>}
            </div>
        </header>
    );
}