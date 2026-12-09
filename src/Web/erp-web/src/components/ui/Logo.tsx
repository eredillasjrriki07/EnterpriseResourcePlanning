import { Box } from 'lucide-react';

// The blue square with the cube. onDark is for the dark panel and the module rail.
export function LogoMark({
    onDark = false,
    className = 'h-10 w-10',
}: {
    onDark?: boolean;
    className?: string;
}) {
    return (
        <span
            className={`inline-flex shrink-0 items-center justify-center rounded-xl text-white ${onDark ? 'bg-brand-500' : 'bg-brand-700'
                } ${className}`}
        >
            <Box className="h-1/2 w-1/2" aria-hidden="true" />
        </span>
    );
}

export function Logo({ onDark = false }: { onDark?: boolean }) {
    return (
        <span className="inline-flex items-center gap-3">
            <LogoMark onDark={onDark} />
            <span className={`text-lg font-bold ${onDark ? 'text-white' : 'text-ink-900'}`}>ERP</span>
        </span>
    );
}