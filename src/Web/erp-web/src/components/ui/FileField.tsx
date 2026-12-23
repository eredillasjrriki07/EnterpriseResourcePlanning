'use client';

import { useId } from 'react';

interface FileFieldProps {
    label: string;
    accept?: string;
    hint?: string;
    error?: string;
    onChange: (file: File | null) => void;
}

// To empty it, give it another key
export function FileField({ label, accept, hint, error, onChange }: FileFieldProps) {
    const id = useId();
    const messageId = `${id}-message`;

    return (
        <div>
            <label htmlFor={id} className="block text-sm font-semibold text-ink-900">
                {label}
            </label>

            <input
                id={id}
                type="file"
                accept={accept}
                aria-invalid={error ? true : undefined}
                aria-describedby={error || hint ? messageId : undefined}
                onChange={(event) => onChange(event.target.files?.[0] ?? null)}
                className={`mt-2 block w-full rounded-lg border bg-white p-1.5 text-sm text-slate-600 file:mr-3 file:h-8 file:cursor-pointer file:rounded-md file:border-0 file:bg-brand-100 file:px-3 file:text-sm file:font-semibold file:text-brand-700 focus:border-brand-600 focus:outline-none focus:ring-2 focus:ring-brand-600/20 ${error ? 'border-red-400' : 'border-slate-300'}`}
            />

            {(error || hint) && (
                <p id={messageId} className={`mt-1.5 text-sm ${error ? 'text-red-600' : 'text-slate-500'}`}>
                    {error ?? hint}
                </p>
            )}
        </div>
    );
}
