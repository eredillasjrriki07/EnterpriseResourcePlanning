import { initials } from '@/lib/format';

const sizes = {
    sm: 'h-8 w-8 text-xs',
    md: 'h-10 w-10 text-sm',
    lg: 'h-12 w-12 text-base',
};

interface AvatarProps {
    name: string | null | undefined;
    size?: keyof typeof sizes;
    onDark?: boolean; // for the module rail
}

export function Avatar({ name, size = 'md', onDark = false }: AvatarProps) {
    return (
        <span
            aria-hidden="true"
            className={`inline-flex shrink-0 items-center justify-center rounded-full font-semibold ${sizes[size]} ${onDark ? 'bg-ink-800 text-brand-200' : 'bg-brand-100 text-brand-700'
                }`}
        >
            {initials(name)}
        </span>
    );
}