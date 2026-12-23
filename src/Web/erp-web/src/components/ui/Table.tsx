import type { ReactNode } from 'react';

interface TableProps {
    children: ReactNode;
    compact?: boolean; // less space between the columns, for a table in a part of the page
}

export function Table({ children, compact = false }: TableProps) {
    return (
        // relative: text that is hidden for screen readers must scroll with the table, and not widen the page
        <div className="relative overflow-x-auto">
            <table
                className={`w-full text-left text-sm ${compact
                        ? 'min-w-[32rem] [&_td:not(:first-child)]:pl-2 [&_td:not(:last-child)]:pr-2 [&_th:not(:first-child)]:pl-2 [&_th:not(:last-child)]:pr-2'
                        : 'min-w-[40rem]'
                    }`}
            >
                {children}
            </table>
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