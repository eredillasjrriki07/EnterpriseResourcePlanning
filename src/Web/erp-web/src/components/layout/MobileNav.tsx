'use client';

import Link from 'next/link';
import { useEffect, useState } from 'react';
import { usePathname } from 'next/navigation';
import { House, LogOut, Menu, X, type LucideIcon } from 'lucide-react';
import { useLogoutMutation } from '@/lib/api/authApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { visibleModules } from '@/lib/modules';
import { Avatar } from '@/components/ui/Avatar';
import { LogoMark } from '@/components/ui/Logo';

const itemClasses = 'flex w-full items-center gap-3 rounded-lg px-3 py-3 text-sm font-medium';

function DrawerLink({
    href,
    icon: Icon,
    label,
    active,
    onNavigate,
}: {
    href: string;
    icon: LucideIcon;
    label: string;
    active: boolean;
    onNavigate: () => void;
}) {
    return (
        <Link
            href={href}
            onClick={onNavigate}
            aria-current={active ? 'page' : undefined}
            className={`${itemClasses} ${active ? 'bg-ink-800 text-white' : 'text-slate-300 hover:bg-white/5 hover:text-white'}`}
        >
            <Icon className="h-5 w-5" aria-hidden="true" />
            {label}
        </Link>
    );
}

export function MobileNav() {
    const pathname = usePathname();
    const { me } = usePermissions();
    const [logout] = useLogoutMutation();
    const [open, setOpen] = useState(false);

    // Escape closes the drawer
    useEffect(() => {
        if (!open) return;

        function onKeyDown(event: KeyboardEvent) {
            if (event.key === 'Escape') setOpen(false);
        }

        window.addEventListener('keydown', onKeyDown);

        return () => window.removeEventListener('keydown', onKeyDown);
    }, [open]);

    const available = visibleModules(me?.permissions ?? []);
    const close = () => setOpen(false);

    return (
        <>
            <header className="sticky top-0 z-30 flex h-14 items-center justify-between bg-ink-900 px-4 md:hidden">
                <Link href="/" className="flex items-center gap-3">
                    <LogoMark onDark className="h-8 w-8" />
                    <span className="font-bold text-white">ERP</span>
                </Link>

                <button
                    type="button"
                    aria-label="Open the menu"
                    aria-expanded={open}
                    onClick={() => setOpen(true)}
                    className="rounded-lg p-2 text-white hover:bg-white/10"
                >
                    <Menu className="h-6 w-6" aria-hidden="true" />
                </button>
            </header>

            {open && (
                <div className="fixed inset-0 z-40 md:hidden" role="dialog" aria-modal="true" aria-label="Menu">
                    <button type="button" aria-label="Close the menu" onClick={close} className="absolute inset-0 bg-ink-900/60" />

                    <nav className="absolute inset-y-0 left-0 flex w-72 max-w-[85vw] flex-col bg-ink-900 p-4">
                        <div className="mb-4 flex items-center justify-between">
                            <span className="text-sm font-semibold uppercase tracking-wider text-slate-400">Menu</span>

                            <button
                                type="button"
                                aria-label="Close the menu"
                                onClick={close}
                                className="rounded-lg p-2 text-slate-300 hover:bg-white/10 hover:text-white"
                            >
                                <X className="h-5 w-5" aria-hidden="true" />
                            </button>
                        </div>

                        <div className="flex-1 space-y-1 overflow-y-auto">
                            <DrawerLink href="/" icon={House} label="Home" active={pathname === '/'} onNavigate={close} />

                            {available.map((module) =>
                                module.status === 'installed' ? (
                                    <DrawerLink
                                        key={module.id}
                                        href={module.href}
                                        icon={module.icon}
                                        label={module.name}
                                        active={pathname.startsWith(module.href)}
                                        onNavigate={close}
                                    />
                                ) : (
                                    <div
                                        key={module.id}
                                        aria-disabled="true"
                                        className={`${itemClasses} cursor-not-allowed text-slate-600`}
                                    >
                                        <module.icon className="h-5 w-5" aria-hidden="true" />
                                        {module.name}
                                        <span className="ml-auto text-xs">Planned</span>
                                    </div>
                                ),
                            )}
                        </div>

                        <div className="space-y-1 border-t border-white/10 pt-3">
                            <Link
                                href="/account"
                                onClick={close}
                                className={`${itemClasses} ${pathname.startsWith('/account') ? 'bg-ink-800 text-white' : 'text-slate-300 hover:bg-white/5 hover:text-white'
                                    }`}
                            >
                                <Avatar name={me?.displayName} size="sm" onDark />
                                <span className="min-w-0 truncate">{me?.displayName ?? 'Account'}</span>
                            </Link>

                            <button
                                type="button"
                                onClick={() => logout()}
                                className={`${itemClasses} text-slate-300 hover:bg-white/5 hover:text-white`}
                            >
                                <LogOut className="h-5 w-5" aria-hidden="true" />
                                Sign out
                            </button>
                        </div>
                    </nav>
                </div>
            )}
        </>
    );
}