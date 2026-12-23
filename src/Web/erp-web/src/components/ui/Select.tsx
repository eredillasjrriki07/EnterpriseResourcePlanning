'use client';

import { useId, type SelectHTMLAttributes } from 'react';

interface SelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
    label?: string; // without a label, pass aria-label
    compact?: boolean; // the shorter version, for the "rows per page" box
}

export function Select({ label, compact = false, className = '', children, ...props }: SelectProps) {
    const id = useId();

    const select = (
        <select
            id={id}
            className={`w-full rounded-lg border border-slate-300 bg-white px-3 text-sm text-ink-900 focus:border-brand-600 focus:outline-none focus:ring-2 focus:ring-brand-600/20 disabled:bg-slate-100 ${compact ? 'h-10' : 'h-11'
                } ${className}`}
            {...props}
        >
            {children}
        </select>
    );

    if (!label) {
        return select;
    }

    return (
        <div>
            <label htmlFor={id} className="block text-sm font-semibold text-ink-900">
                {label}
            </label>
            <div className="mt-2">{select}</div>
        </div>
    );
}