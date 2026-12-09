import type { ReactNode } from 'react';

export function PlaceholderPanel({ title, children }: { title: string; children?: ReactNode }) {
    return (
        <div className="flex min-h-[18rem] flex-col items-center justify-center rounded-2xl border-2 border-dashed border-slate-300 p-10 text-center">
            <h2 className="font-semibold text-ink-900">{title}</h2>
            {children && <p className="mt-2 max-w-md text-sm text-slate-500">{children}</p>}
        </div>
    );
}