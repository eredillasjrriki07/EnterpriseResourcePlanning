'use client';

import Link from 'next/link';
import { useState, type ReactNode } from 'react';
import { RefreshCw } from 'lucide-react';
import { formatFullDateTime, outcomeTone } from '@/features/audit/auditFormat';
import { useGetMasterDataAuditQuery } from '@/lib/api/masterDataAuditApi';
import type { MasterDataAuditItem } from '@/lib/api/masterDataTypes';
import { formatDateTime } from '@/lib/format';
import { PageHeader } from '@/components/layout/PageHeader';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Select } from '@/components/ui/Select';
import { Td, Th } from '@/components/ui/Table';
import { PagedCard } from '../shared/PagedCard';
import { label } from '../shared/text';
import { actionName, actorName, auditSubjects, detailRows, subjectHref, subjectName } from './describe';

const ranges = { '1': 'Last 24 hours', '7': 'Last 7 days', '30': 'Last 30 days', '': 'All time' };

function startOf(days: string): string | undefined {
    return days ? new Date(Date.now() - Number(days) * 86_400_000).toISOString() : undefined;
}

export function MasterDataAuditView() {
    const [subjectType, setSubjectType] = useState('');
    const [range, setRange] = useState('7');
    // Computed when the range is chosen: a new value on every render would reload the list all the time
    const [from, setFrom] = useState(() => startOf('7'));
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);
    const [selectedId, setSelectedId] = useState<string | null>(null);

    const query = useGetMasterDataAuditQuery(
        { subjectType: subjectType || undefined, from, page, size },
        { refetchOnMountOrArgChange: true },
    );

    const selected = query.data?.items.find((entry) => entry.id === selectedId) ?? null;

    return (
        <>
            <PageHeader title="Audit history" description="Who changed what in the master data, and when." />

            <div className="grid grid-cols-1 items-start gap-6 xl:grid-cols-[minmax(0,1fr)_22rem]">
                <PagedCard
                    what="The audit history"
                    query={query}
                    empty="No entries match your filters."
                    onPageChange={setPage}
                    onSizeChange={(next) => {
                        setSize(next);
                        setPage(1);
                    }}
                    toolbar={
                        <div className="grid gap-3 sm:grid-cols-[1fr_1fr_auto]">
                            <Select
                                aria-label="Filter by record"
                                value={subjectType}
                                onChange={(e) => {
                                    setSubjectType(e.target.value);
                                    setPage(1);
                                }}
                            >
                                <option value="">All records</option>
                                {auditSubjects.map((subject) => (
                                    <option key={subject} value={subject}>
                                        {label(subject)}
                                    </option>
                                ))}
                            </Select>

                            <Select
                                aria-label="Date range"
                                value={range}
                                onChange={(e) => {
                                    setRange(e.target.value);
                                    setFrom(startOf(e.target.value));
                                    setPage(1);
                                }}
                            >
                                {/* A list and not Object.entries, which would put the number keys in another order */}
                                {(['1', '7', '30', ''] as const).map((days) => (
                                    <option key={days} value={days}>
                                        {ranges[days]}
                                    </option>
                                ))}
                            </Select>

                            <Button
                                variant="secondary"
                                loading={query.isFetching && !query.isLoading}
                                onClick={() => query.refetch()}
                            >
                                <RefreshCw className="h-4 w-4" aria-hidden="true" />
                                Refresh
                            </Button>
                        </div>
                    }
                    head={
                        <>
                            <Th>Time</Th>
                            <Th>Actor</Th>
                            <Th>Action</Th>
                            <Th>Record</Th>
                        </>
                    }
                    row={(entry) => {
                        const active = entry.id === selectedId;

                        return (
                            // A plain row, because it needs to be clickable and reachable with the keyboard
                            <tr
                                key={entry.id}
                                tabIndex={0}
                                aria-selected={active}
                                onClick={() => setSelectedId(entry.id)}
                                onKeyDown={(event) => {
                                    if (event.key === 'Enter' || event.key === ' ') {
                                        event.preventDefault();
                                        setSelectedId(entry.id);
                                    }
                                }}
                                className={`cursor-pointer border-t border-line outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-brand-600 ${active ? 'bg-brand-50' : 'hover:bg-slate-50'}`}
                            >
                                <Td className="whitespace-nowrap">{formatDateTime(entry.occurredAt)}</Td>
                                <Td className="font-semibold">{actorName(entry)}</Td>
                                <Td>{actionName(entry.action)}</Td>
                                <Td>{subjectName(entry)}</Td>
                            </tr>
                        );
                    }}
                />

                <div className="xl:sticky xl:top-6">
                    <DetailPanel entry={selected} />
                </div>
            </div>
        </>
    );
}

function Row({ name, children }: { name: string; children: ReactNode }) {
    return (
        <div className="flex items-start justify-between gap-4 border-t border-line py-3 first:border-t-0 first:pt-0 last:pb-0">
            <dt className="shrink-0 text-slate-500">{name}</dt>
            <dd className="min-w-0 break-words text-right font-medium">{children}</dd>
        </div>
    );
}

function DetailPanel({ entry }: { entry: MasterDataAuditItem | null }) {
    if (!entry) {
        return <Card className="p-6 text-sm text-slate-500">Select an entry in the list to see its details.</Card>;
    }

    const href = subjectHref(entry);
    const rows = detailRows(entry);

    return (
        <Card className="overflow-hidden">
            <div className="border-b border-line px-6 py-4">
                <p className="font-mono text-xs text-teal-800">{entry.action}</p>
                <h2 className="mt-1 break-words text-lg font-bold">{subjectName(entry)}</h2>
                {href && (
                    <Link href={href} className="text-sm font-semibold text-brand-700 hover:underline">
                        Open the record
                    </Link>
                )}
            </div>

            <div className="p-6">
                <dl className="text-sm">
                    <Row name="Time">{formatFullDateTime(entry.occurredAt)}</Row>
                    <Row name="Actor">{actorName(entry)}</Row>
                    <Row name="Outcome">
                        <Badge tone={outcomeTone(entry.outcome)}>{entry.outcome}</Badge>
                    </Row>
                    <Row name="Correlation id">
                        <span className="break-all font-mono text-xs">{entry.correlationId ?? '—'}</span>
                    </Row>
                </dl>

                {rows.length > 0 && (
                    <div className="mt-6">
                        <h3 className="text-sm font-bold">Details</h3>
                        <dl className="mt-2 text-sm">
                            {rows.map((row) => (
                                <Row key={row.label} name={row.label}>
                                    {row.value}
                                </Row>
                            ))}
                        </dl>
                    </div>
                )}
            </div>
        </Card>
    );
}
