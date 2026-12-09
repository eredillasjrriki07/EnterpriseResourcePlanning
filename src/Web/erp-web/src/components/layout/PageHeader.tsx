import Link from 'next/link';
import type { ReactNode } from 'react';

export interface Crumb {
    label: string;
    href?: string; // the last crumb has no link
}

interface PageHeaderProps {
    title: string;
    description?: string;
    breadcrumb?: Crumb[];
    action?: ReactNode;
}

export function PageHeader({ title, description, breadcrumb, action }: PageHeaderProps) {
    return (
        <header className="mb-6">
            {breadcrumb && (
                <nav aria-label="Breadcrumb" className="mb-2 flex items-center gap-2 text-sm text-slate-500">
                    {breadcrumb.map((crumb, index) => (
                        <span key={crumb.label} className="flex items-center gap-2">
                            {index > 0 && <span aria-hidden="true">/</span>}
                            {crumb.href ? (
                                <Link href={crumb.href} className="text-brand-700 hover:underline">
                                    {crumb.label}
                                </Link>
                            ) : (
                                <span>{crumb.label}</span>
                            )}
                        </span>
                    ))}
                </nav>
            )}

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