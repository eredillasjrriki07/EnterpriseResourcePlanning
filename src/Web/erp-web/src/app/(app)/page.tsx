'use client';

import Link from 'next/link';
import { useMemo } from 'react';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { firstName, greeting, longDate } from '@/lib/format';
import { visibleModules, type ModuleDefinition } from '@/lib/modules';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';

function ModuleCard({ module }: { module: ModuleDefinition }) {
    const Icon = module.icon;

    if (module.status === 'installed') {
        return (
            <Link
                href={module.href}
                className="flex flex-col rounded-xl border border-line bg-white p-6 transition-shadow hover:shadow-md"
            >
                <span className="mb-5 inline-flex h-12 w-12 items-center justify-center rounded-xl bg-brand-100 text-brand-700">
                    <Icon className="h-6 w-6" aria-hidden="true" />
                </span>
                <span className="text-xl font-bold">{module.name}</span>
                <span className="mt-1 text-slate-500">{module.description}</span>
                <span className="mt-5 font-semibold text-brand-700">Open module</span>
            </Link>
        );
    }

    // Not built yet: a dashed card that can't be opened
    return (
        <div className="flex flex-col rounded-xl border-2 border-dashed border-slate-300 p-6">
            <span className="mb-5 inline-flex h-12 w-12 items-center justify-center rounded-xl bg-slate-100 text-slate-500">
                <Icon className="h-6 w-6" aria-hidden="true" />
            </span>
            <span className="text-xl font-bold">{module.name}</span>
            <span className="mt-1 text-slate-500">{module.description}</span>
            <span className="mt-5">
                <Badge>Planned</Badge>
            </span>
        </div>
    );
}

export default function HomePage() {
    const { me, isError, refetch } = usePermissions();
    const now = useMemo(() => new Date(), []);

    // Installed modules first, then the planned ones
    const available = visibleModules(me?.permissions ?? [])
        .slice()
        .sort((a, b) => Number(b.status === 'installed') - Number(a.status === 'installed'));

    return (
        <main className="min-w-0 flex-1 px-8 py-10 lg:px-14">
            <p className="text-sm font-semibold text-slate-500">{longDate(now)}</p>

            <h1 className="mt-2 text-4xl font-bold tracking-tight">
                {me ? `${greeting(now)}, ${firstName(me.displayName)}` : greeting(now)}
            </h1>
            <p className="mt-2 text-slate-500">Choose a module to continue.</p>

            {isError && (
                <div className="mt-8 max-w-xl">
                    <Alert
                        tone="error"
                        title="Your profile could not be loaded."
                        action={
                            <button type="button" onClick={() => refetch()} className="font-semibold underline">
                                Try again
                            </button>
                        }
                    />
                </div>
            )}

            <div className="mt-8 grid max-w-6xl gap-4 sm:grid-cols-2 xl:grid-cols-4">
                {available.map((module) => (
                    <ModuleCard key={module.id} module={module} />
                ))}
            </div>

            <p className="mt-8 text-sm text-slate-500">
                Modules appear here once installed, and only when your roles grant you access to them.
            </p>
        </main>
    );
}