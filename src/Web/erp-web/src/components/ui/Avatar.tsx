import { initials } from '@/lib/format';

const sizes = {
    sm: 'h-8 w-8 text-xs',
    md: 'h-10 w-10 text-sm',
    lg: 'h-14 w-14 text-lg',
};

interface AvatarProps {
    name: string | null | undefined;
    size?: keyof typeof sizes;
    onDark?: boolean; // for the module rail
    muted?: boolean; // gray, for a deactivated user
}

export function Avatar({ name, size = 'md', onDark = false, muted = false }: AvatarProps) {
    const color = onDark
        ? 'bg-ink-800 text-brand-200'
        : muted
            ? 'bg-slate-200 text-slate-600'
            : 'bg-brand-100 text-brand-700';

    return (
        <span
            aria-hidden="true"
            className={`inline-flex shrink-0 items-center justify-center rounded-full font-semibold ${sizes[size]} ${color}`}
        >
            {initials(name)}
        </span>
    );
}