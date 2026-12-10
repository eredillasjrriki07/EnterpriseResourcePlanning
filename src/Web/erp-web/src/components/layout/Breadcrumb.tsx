import Link from 'next/link';

export interface Crumb {
    label: string;
    href?: string; // the last crumb has no link
}

export function Breadcrumb({ items }: { items: Crumb[] }) {
    return (
        <nav aria-label="Breadcrumb" className="mb-2 flex items-center gap-2 text-sm text-slate-500">
            {items.map((crumb, index) => (
                <span key={`${index}-${crumb.label}`} className="flex items-center gap-2">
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
    );
}