'use client';

import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { House, LogOut, type LucideIcon } from 'lucide-react';
import { useLogoutMutation } from '@/lib/api/authApi';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { visibleModules } from '@/lib/modules';
import { Avatar } from '@/components/ui/Avatar';
import { LogoMark } from '@/components/ui/Logo';

const itemClasses =
    'flex w-full flex-col items-center gap-1 rounded-xl px-1 py-2.5 text-[11px] font-medium leading-tight transition-colors';

const idleClasses = 'text-slate-400 hover:bg-white/5 hover:text-white';
const activeClasses = 'bg-ink-800 text-white';

function RailLink({
    href,
    icon: Icon,
    label,
    active,
}: {
    href: string;
    icon: LucideIcon;
    label: string;
    active: boolean;
}) {
    return (
        <Link
            href={href}
            aria-current={active ? 'page' : undefined}
            className={`${itemClasses} ${active ? activeClasses : idleClasses}`}
        >
            <Icon className="h-5 w-5" aria-hidden="true" />
            {label}
        </Link>
    );
}

// A module that isn't built yet: shown, but it can't be opened
function PlannedItem({ icon: Icon, label }: { icon: LucideIcon; label: string }) {
    return (
        <div
            aria-disabled="true"
            title="Planned"
            className={`${itemClasses} cursor-not-allowed text-slate-600`}
        >
            <Icon className="h-5 w-5" aria-hidden="true" />
            {label}
        </div>
    );
}

export function ModuleRail() {
    const pathname = usePathname();
    const { me } = usePermissions();
    const [logout, { isLoading: signingOut }] = useLogoutMutation();

    const available = visibleModules(me?.permissions ?? []);

    return (
        <aside className="sticky top-0 hidden h-screen w-20 shrink-0 flex-col items-center bg-ink-900 py-5 md:flex">
            <Link href="/" aria-label="ERP home" className="mb-6">
                <LogoMark onDark />
            </Link>

            <nav aria-label="Modules" className="flex w-full flex-1 flex-col gap-1 overflow-y-auto px-2">
                <RailLink href="/" icon={House} label="Home" active={pathname === '/'} />

                {available.map((module) =>
                    module.status === 'installed' ? (
                        <RailLink
                            key={module.id}
                            href={module.href}
                            icon={module.icon}
                            label={module.railLabel}
                            active={pathname.startsWith(module.href)}
                        />
                    ) : (
                        <PlannedItem key={module.id} icon={module.icon} label={module.railLabel} />
                    ),
                )}
            </nav>

            <div className="flex w-full flex-col gap-1 px-2">
                <Link
                    href="/account"
                    aria-current={pathname.startsWith('/account') ? 'page' : undefined}
                    className={`${itemClasses} ${pathname.startsWith('/account') ? activeClasses : idleClasses}`}
                >
                    <Avatar name={me?.displayName} size="sm" onDark />
                    Account
                </Link>

                <button
                    type="button"
                    onClick={() => logout()}
                    disabled={signingOut}
                    className={`${itemClasses} ${idleClasses} disabled:opacity-60`}
                >
                    <LogOut className="h-5 w-5" aria-hidden="true" />
                    Sign out
                </button>
            </div>
        </aside>
    );
}