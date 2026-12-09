import type { ReactNode } from 'react';

export function Table({ children }: { children: ReactNode }) {
    return (
        <div className="overflow-x-auto">
            <table className="w-full min-w-[40rem] text-left text-sm">{children}</table>
        </div>
    );
}

export function Th({ children, className = '' }: { children?: ReactNode; className?: string }) {
    return (
        <th
            scope="col"
            className={`bg-slate-100 px-6 py-3 text-xs font-semibold uppercase tracking-wider text-slate-500 ${className}`}
        >
            {children}
        </th>
    );
}

export function Tr({ children, className = '' }: { children: ReactNode; className?: string }) {
    return <tr className={`border-t border-line ${className}`}>{children}</tr>;
}

export function Td({ children, className = '' }: { children?: ReactNode; className?: string }) {
    return <td className={`px-6 py-4 align-middle ${className}`}>{children}</td>;
}