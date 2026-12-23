'use client';

import { useId, type TextareaHTMLAttributes } from 'react';

interface TextAreaProps extends TextareaHTMLAttributes<HTMLTextAreaElement> {
    label: string;
    error?: string;
    hint?: string;
}

// The same look as TextField, for longer text
export function TextArea({ label, error, hint, rows = 3, className = '', ...props }: TextAreaProps) {
    const id = useId();
    const messageId = `${id}-message`;

    return (
        <div>
            <label htmlFor={id} className="block text-sm font-semibold text-ink-900">
                {label}
            </label>

            <textarea
                id={id}
                rows={rows}
                aria-invalid={error ? true : undefined}
                aria-describedby={error || hint ? messageId : undefined}
                className={`mt-2 block w-full rounded-lg border bg-white px-3.5 py-2.5 text-sm text-ink-900 placeholder:text-slate-400 focus:outline-none focus:ring-2 read-only:bg-slate-100 read-only:text-slate-500 disabled:bg-slate-100 ${error
                        ? 'border-red-400 focus:border-red-500 focus:ring-red-500/20'
                        : 'border-slate-300 focus:border-brand-600 focus:ring-brand-600/20'
                    } ${className}`}
                {...props}
            />

            {(error || hint) && (
                <p id={messageId} className={`mt-1.5 text-sm ${error ? 'text-red-600' : 'text-slate-500'}`}>
                    {error ?? hint}
                </p>
            )}
        </div>
    );
}
