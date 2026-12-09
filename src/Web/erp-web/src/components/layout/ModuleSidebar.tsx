'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import type { LucideIcon } from 'lucide-react';
import { usePermissions } from '@/lib/hooks/usePermissions';

export interface NavItem {
    href: string;
    label: string;
    icon: LucideIcon;
    permission: string; // the page is listed only for people who hold this permission
}

export function ModuleSidebar({ title, items }: { title: string; items: NavItem[] }) {
    const pathname = usePathname();
    const { can } = usePermissions();

    const allowed = items.filter((item) => can(item.permission));

    return (
        <nav
            aria-label={title}
            className="sticky top-0 hidden h-screen w-60 shrink-0 border-r border-line bg-white px-3 py-6 md:block"
        >
            <p className="px-3 text-[11px] font-semibold uppercase tracking-wider text-slate-500">Module</p>
            <p className="mb-4 px-3 text-lg font-bold text-ink-900">{title}</p>

            <ul className="space-y-1">
                {allowed.map(({ href, label, icon: Icon }) => {
                    const active = pathname.startsWith(href);

                    return (
                        <li key={href}>
                            <Link
                                href={href}
                                aria-current={active ? 'page' : undefined}
                                className={`flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors ${active ? 'bg-brand-100 text-brand-700' : 'text-ink-900 hover:bg-slate-50'
                                    }`}
                            >
                                <Icon className="h-[18px] w-[18px]" aria-hidden="true" />
                                {label}
                            </Link>
                        </li>
                    );
                })}
            </ul>
        </nav>
    );
}