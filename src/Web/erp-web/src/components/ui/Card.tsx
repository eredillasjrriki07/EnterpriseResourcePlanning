import type { ReactNode } from 'react';

// The white panel with a thin border. Add your own padding (for example p-8), because
// tables and lists inside cards run edge to edge.
export function Card({ children, className = '' }: { children: ReactNode; className?: string }) {
    return <div className={`rounded-xl border border-line bg-white ${className}`}>{children}</div>;
}