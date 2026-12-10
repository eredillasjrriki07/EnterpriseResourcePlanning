import type { InputHTMLAttributes } from 'react';

// The plain search box of the table toolbars. Pass aria-label.
export function SearchInput({ className = '', ...props }: InputHTMLAttributes<HTMLInputElement>) {
    return (
        <input
            type="search"
            className={`h-11 w-full rounded-lg border border-slate-300 bg-white px-3.5 text-sm text-ink-900 placeholder:text-slate-400 focus:border-brand-600 focus:outline-none focus:ring-2 focus:ring-brand-600/20 ${className}`}
            {...props}
        />
    );
}