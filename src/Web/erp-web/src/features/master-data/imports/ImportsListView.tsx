'use client';

import Link from 'next/link';
import { useState } from 'react';
import { ChevronRight, FileUp } from 'lucide-react';
import { useGetImportsQuery } from '@/lib/api/filesApi';
import type { ImportBatchStatus, ImportEntityKind } from '@/lib/api/masterDataTypes';
import { formatDateTime } from '@/lib/format';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Badge } from '@/components/ui/Badge';
import { ButtonLink } from '@/components/ui/Button';
import { Select } from '@/components/ui/Select';
import { Td, Th, Tr } from '@/components/ui/Table';
import { PagedCard } from '../shared/PagedCard';
import { importKinds, statusText } from './importText';

export function ImportsListView() {
    const { can } = usePermissions();
    const [entityKind, setEntityKind] = useState<ImportEntityKind | ''>('');
    const [status, setStatus] = useState<ImportBatchStatus | ''>('');
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);

    const query = useGetImportsQuery({
        entityKind: entityKind || undefined,
        status: status || undefined,
        page,
        size,
    });

    return (
        <>
            <PageHeader
                title="Imports"
                description="Add many partners or items at once from a CSV file. Every file is checked before anything is saved."
                action={
                    Object.values(importKinds).some(({ permission }) => can(permission)) && (
                        <ButtonLink href="/master-data/imports/new">
                            <FileUp className="h-4 w-4" aria-hidden="true" />
                            New import
                        </ButtonLink>
                    )
                }
            />

            <PagedCard
                what="The imports"
                query={query}
                empty="No imports match your filters."
                onPageChange={setPage}
                onSizeChange={(next) => {
                    setSize(next);
                    setPage(1);
                }}
                toolbar={
                    <div className="grid gap-3 sm:grid-cols-[14rem_14rem]">
                        <Select
                            aria-label="Filter by content"
                            value={entityKind}
                            onChange={(e) => {
                                setEntityKind(e.target.value as ImportEntityKind | '');
                                setPage(1);
                            }}
                        >
                            <option value="">Partners and items</option>
                            {Object.entries(importKinds).map(([kind, { label }]) => (
                                <option key={kind} value={kind}>
                                    {label}
                                </option>
                            ))}
                        </Select>

                        <Select
                            aria-label="Filter by status"
                            value={status}
                            onChange={(e) => {
                                setStatus(e.target.value as ImportBatchStatus | '');
                                setPage(1);
                            }}
                        >
                            <option value="">All statuses</option>
                            {Object.entries(statusText).map(([name, { label }]) => (
                                <option key={name} value={name}>
                                    {label}
                                </option>
                            ))}
                        </Select>
                    </div>
                }
                head={
                    <>
                        <Th>File</Th>
                        <Th>Content</Th>
                        <Th>Rows</Th>
                        <Th>Status</Th>
                        <Th>Uploaded</Th>
                        <Th className="w-12">
                            <span className="sr-only">Open</span>
                        </Th>
                    </>
                }
                row={(batch) => (
                    <Tr key={batch.id} className="hover:bg-slate-50">
                        <Td>
                            <Link
                                href={`/master-data/imports/${batch.id}`}
                                className="break-all font-semibold text-ink-900 hover:text-brand-700"
                            >
                                {batch.fileName}
                            </Link>
                        </Td>
                        <Td>{importKinds[batch.entityKind].label}</Td>
                        <Td>
                            {batch.totalRows}
                            {batch.failedCount > 0 && (
                                <span className="block text-red-600">{batch.failedCount} with errors</span>
                            )}
                        </Td>
                        <Td>
                            <Badge tone={statusText[batch.status].tone}>{statusText[batch.status].label}</Badge>
                        </Td>
                        <Td>{formatDateTime(batch.createdAt)}</Td>
                        <Td className="text-right">
                            <Link
                                href={`/master-data/imports/${batch.id}`}
                                aria-label={`Open ${batch.fileName}`}
                                className="inline-flex text-slate-400 hover:text-brand-700"
                            >
                                <ChevronRight className="h-5 w-5" aria-hidden="true" />
                            </Link>
                        </Td>
                    </Tr>
                )}
            />
        </>
    );
}
