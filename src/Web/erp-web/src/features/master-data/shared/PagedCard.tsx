'use client';

import type { ReactNode } from 'react';
import type { PagedResult } from '@/lib/api/types';
import { Card } from '@/components/ui/Card';
import { Pager } from '@/components/ui/Pager';
import { Table } from '@/components/ui/Table';
import { LoadError, Loading } from './Loading';

interface PagedCardProps<T> {
    what: string; // "The items"
    toolbar: ReactNode;
    query: {
        data?: PagedResult<T>;
        isLoading: boolean;
        isFetching: boolean;
        isError: boolean;
        error?: unknown;
        refetch: () => unknown;
    };
    empty: string;
    head: ReactNode; // the header cells
    row: (item: T) => ReactNode;
    onPageChange: (page: number) => void;
    onSizeChange: (size: number) => void;
}

// A searchable list: filters, table and pager in one card
export function PagedCard<T>({
    what,
    toolbar,
    query,
    empty,
    head,
    row,
    onPageChange,
    onSizeChange,
}: PagedCardProps<T>) {
    const { data, isLoading, isFetching, isError, error, refetch } = query;

    return (
        <Card>
            <div className="p-4">{toolbar}</div>

            {isLoading && (
                <div className="border-t border-line">
                    <Loading />
                </div>
            )}

            {isError && (
                <div className="border-t border-line p-6">
                    <LoadError what={what} error={error} onRetry={refetch} />
                </div>
            )}

            {data && (
                <>
                    {data.items.length === 0 ? (
                        <p className="border-t border-line px-6 py-16 text-center text-slate-500">{empty}</p>
                    ) : (
                        // The table stays on screen while a new page loads, a little faded
                        <div className={isFetching ? 'opacity-60 transition-opacity' : 'transition-opacity'}>
                            <Table>
                                <thead>
                                    <tr>{head}</tr>
                                </thead>
                                <tbody>{data.items.map(row)}</tbody>
                            </Table>
                        </div>
                    )}

                    <Pager
                        page={data.page}
                        size={data.size}
                        totalCount={data.totalCount}
                        itemCount={data.items.length}
                        onPageChange={onPageChange}
                        onSizeChange={onSizeChange}
                    />
                </>
            )}
        </Card>
    );
}
