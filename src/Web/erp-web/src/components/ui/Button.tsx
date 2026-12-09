import Link from 'next/link';
import type { ButtonHTMLAttributes, ReactNode } from 'react';
import { Spinner } from './Spinner';

type Variant = 'primary' | 'secondary' | 'danger' | 'dangerSolid';
type Size = 'md' | 'sm';

const variants: Record<Variant, string> = {
    primary: 'bg-brand-700 text-white hover:bg-brand-800 focus-visible:outline-brand-700',
    secondary:
        'border border-slate-300 bg-white text-ink-900 hover:bg-slate-50 focus-visible:outline-slate-400',
    // The outlined red button: Deactivate, Unlock account
    danger: 'border border-red-300 bg-white text-red-700 hover:bg-red-50 focus-visible:outline-red-600',
    // The solid red button, for the final "yes, delete it" in a confirmation
    dangerSolid: 'bg-red-600 text-white hover:bg-red-700 focus-visible:outline-red-600',
};

const sizes: Record<Size, string> = {
    md: 'h-11 px-4 text-sm',
    sm: 'h-9 px-3 text-sm',
};

function classes(variant: Variant, size: Size, fullWidth: boolean, extra: string) {
    return `inline-flex items-center justify-center gap-2 rounded-lg font-semibold transition-colors focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 disabled:cursor-not-allowed disabled:opacity-60 ${sizes[size]} ${variants[variant]} ${fullWidth ? 'w-full' : ''} ${extra}`;
}

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
    variant?: Variant;
    size?: Size;
    loading?: boolean;
    fullWidth?: boolean;
}

export function Button({
    variant = 'primary',
    size = 'md',
    loading = false,
    fullWidth = false,
    disabled,
    type = 'button', // forms must say type="submit" on purpose
    className = '',
    children,
    ...props
}: ButtonProps) {
    return (
        <button
            type={type}
            disabled={disabled || loading}
            className={classes(variant, size, fullWidth, className)}
            {...props}
        >
            {loading && <Spinner className="h-4 w-4" />}
            {children}
        </button>
    );
}

// A link that looks like a button (for example "Invite user", which opens another page)
interface ButtonLinkProps {
    href: string;
    variant?: Variant;
    size?: Size;
    fullWidth?: boolean;
    className?: string;
    children: ReactNode;
}

export function ButtonLink({
    href,
    variant = 'primary',
    size = 'md',
    fullWidth = false,
    className = '',
    children,
}: ButtonLinkProps) {
    return (
        <Link href={href} className={classes(variant, size, fullWidth, className)}>
            {children}
        </Link>
    );
}