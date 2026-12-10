'use client';

import { ChevronLeft, ChevronRight } from 'lucide-react';
import { Button } from './Button';
import { Select } from './Select';

interface PagerProps {
    page: number;
    size: number;
    totalCount: number;
    itemCount: number; // how many rows this page shows
    onPageChange: (page: number) => void;
    onSizeChange: (size: number) => void;
    sizes?: number[];
}

export function Pager({
    page,
    size,
    totalCount,
    itemCount,
    onPageChange,
    onSizeChange,
    sizes = [10, 25, 50, 100],
}: PagerProps) {
    const from = itemCount === 0 ? 0 : (page - 1) * size + 1;
    const to = itemCount === 0 ? 0 : from + itemCount - 1;

    return (
        <div className="flex flex-wrap items-center justify-between gap-3 border-t border-line px-6 py-4 text-sm text-slate-500">
            <div className="flex items-center gap-3">
                <span>Rows per page</span>

                <Select
                    compact
                    aria-label="Rows per page"
                    className="w-24"
                    value={size}
                    onChange={(event) => onSizeChange(Number(event.target.value))}
                >
                    {sizes.map((option) => (
                        <option key={option} value={option}>
                            {option}
                        </option>
                    ))}
                </Select>
            </div>

            <div className="flex items-center gap-3">
                <span>
                    {from} to {to} of {totalCount}
                </span>

                <Button
                    variant="secondary"
                    size="sm"
                    className="w-10 px-0"
                    aria-label="Previous page"
                    disabled={page <= 1}
                    onClick={() => onPageChange(page - 1)}
                >
                    <ChevronLeft className="h-4 w-4" aria-hidden="true" />
                </Button>

                <Button
                    variant="secondary"
                    size="sm"
                    className="w-10 px-0"
                    aria-label="Next page"
                    disabled={page * size >= totalCount}
                    onClick={() => onPageChange(page + 1)}
                >
                    <ChevronRight className="h-4 w-4" aria-hidden="true" />
                </Button>
            </div>
        </div>
    );
}