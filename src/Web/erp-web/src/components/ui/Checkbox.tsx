import type { InputHTMLAttributes } from 'react';

interface CheckboxProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> {
    label: string;
    hint?: string;
}

export function Checkbox({ label, hint, className = '', ...props }: CheckboxProps) {
    return (
        <label
            className={`flex items-start gap-3 text-sm ${props.disabled ? 'cursor-not-allowed opacity-60' : 'cursor-pointer'} ${className}`}
        >
            <input type="checkbox" className="mt-0.5 h-4 w-4 shrink-0 accent-brand-700" {...props} />

            <span className="min-w-0">
                <span className="block font-semibold text-ink-900">{label}</span>
                {hint && <span className="block text-slate-500">{hint}</span>}
            </span>
        </label>
    );
}
