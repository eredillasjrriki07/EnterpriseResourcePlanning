'use client';

import type { ReactNode } from 'react';
import { Card } from '@/components/ui/Card';

interface SelectionListProps<T> {
    label: string;
    items: T[];
    selectedId: string | null;
    onSelect: (id: string) => void;
    depthOf?: (item: T) => number; // how far to indent, for a tree
    children: (item: T) => ReactNode;
}

// The list on the left of a "pick one, edit it on the right" page, with the look of the role list
export function SelectionList<T extends { id: string }>({
    label,
    items,
    selectedId,
    onSelect,
    depthOf = () => 0,
    children,
}: SelectionListProps<T>) {
    return (
        <Card className="p-2">
            <ul className="space-y-1" aria-label={label}>
                {items.map((item) => {
                    const active = item.id === selectedId;

                    return (
                        <li key={item.id} style={{ paddingLeft: `${depthOf(item) * 1.25}rem` }}>
                            <button
                                type="button"
                                aria-current={active ? 'true' : undefined}
                                onClick={() => onSelect(item.id)}
                                className={`block w-full rounded-lg border px-3 py-2.5 text-left transition-colors ${active ? 'border-brand-200 bg-brand-100' : 'border-transparent hover:bg-slate-50'
                                    }`}
                            >
                                {children(item)}
                            </button>
                        </li>
                    );
                })}
            </ul>
        </Card>
    );
}
