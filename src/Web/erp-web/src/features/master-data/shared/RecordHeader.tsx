import type { ReactNode } from 'react';
import { Breadcrumb } from '@/components/layout/Breadcrumb';
import { StatusBadge } from './StatusBadge';

interface RecordHeaderProps {
    list: { label: string; href: string };
    name: string;
    status: string;
    subtitle: string;
    avatar?: ReactNode;
    children: ReactNode; // the buttons
}

export function RecordHeader({ list, name, status, subtitle, avatar, children }: RecordHeaderProps) {
    return (
        <>
            <Breadcrumb items={[list, { label: name }]} />

            <div className="mb-6 flex flex-wrap items-start justify-between gap-4">
                <div className="flex min-w-0 items-center gap-4">
                    {avatar}

                    <div className="min-w-0">
                        <div className="flex flex-wrap items-center gap-3">
                            <h1 className="min-w-0 break-words text-3xl font-bold tracking-tight">{name}</h1>
                            <StatusBadge status={status} />
                        </div>
                        <p className="text-slate-500">{subtitle}</p>
                    </div>
                </div>

                <div className="flex flex-wrap gap-3">{children}</div>
            </div>
        </>
    );
}
