'use client';

import { useId, type InputHTMLAttributes, type ReactNode } from 'react';

interface TextFieldProps extends InputHTMLAttributes<HTMLInputElement> {
    label: string;
    error?: string; // shown in red under the input
    hint?: string;
    labelAction?: ReactNode; // on the right of the label, for example "Forgot password?"
}

export function TextField({ label, error, hint, labelAction, className = '', ...props }: TextFieldProps) {
    const id = useId();
    const messageId = `${id}-message`;

    return (
        <div>
            <div className="flex items-center justify-between">
                <label htmlFor={id} className="text-sm font-semibold text-ink-900">
                    {label}
                </label>
                {labelAction}
            </div>

            <input
                id={id}
                aria-invalid={error ? true : undefined}
                aria-describedby={error || hint ? messageId : undefined}
                className={`mt-2 block h-11 w-full rounded-lg border bg-white px-3.5 text-sm text-ink-900 placeholder:text-slate-400 focus:outline-none focus:ring-2 read-only:bg-slate-100 read-only:text-slate-500 disabled:bg-slate-100 ${error
                        ? 'border-red-400 focus:border-red-500 focus:ring-red-500/20'
                        : 'border-slate-300 focus:border-brand-600 focus:ring-brand-600/20'
                    } ${className}`}
                {...props}
            />

            {error ? (
                <p id={messageId} className="mt-1.5 text-sm text-red-600">
                    {error}
                </p>
            ) : hint ? (
                <p id={messageId} className="mt-1.5 text-sm text-slate-500">
                    {hint}
                </p>
            ) : null}
        </div>
    );
}