'use client';

import { useState } from 'react';
import { RefreshCw } from 'lucide-react';
import { useGetAuditLogsQuery } from '@/lib/api/auditApi';
import { toApiError } from '@/lib/api/errors';
import { formatDateTime } from '@/lib/format';
import { useDebouncedValue } from '@/lib/hooks/useDebouncedValue';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Pager } from '@/components/ui/Pager';
import { SearchInput } from '@/components/ui/SearchInput';
import { Select } from '@/components/ui/Select';
import { Spinner } from '@/components/ui/Spinner';
import { Table, Td, Th } from '@/components/ui/Table';
import { AuditDetailPanel } from './AuditDetailPanel';
import { actorLabel, auditActions, outcomeTone, parseDetails, subjectLabel } from './auditFormat';

type Range = '24h' | '7d' | '30d' | 'all';

const ranges: Record<Range, { label: string; hours: number | null }> = {
    '24h': { label: 'Last 24 hours', hours: 24 },
    '7d': { label: 'Last 7 days', hours: 24 * 7 },
    '30d': { label: 'Last 30 days', hours: 24 * 30 },
    all: { label: 'All time', hours: null },
};

// The start of the range, as an ISO date. It is computed when the range is chosen, and not on
// every render, because a changing value would make the list reload all the time.
function startOf(range: Range): string | undefined {
    const hours = ranges[range].hours;

    return hours === null ? undefined : new Date(Date.now() - hours * 3_600_000).toISOString();
}

export function AuditLogView() {
    const [text, setText] = useState('');
    const [action, setAction] = useState('');
    const [outcome, setOutcome] = useState('');
    const [range, setRange] = useState<Range>('7d');
    const [from, setFrom] = useState<string | undefined>(() => startOf('7d'));
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);
    const [selectedId, setSelectedId] = useState<string | null>(null);

    // The search runs when the person stops typing
    const debouncedText = useDebouncedValue(text.trim());

    const { data, isLoading, isFetching, isError, error, refetch } = useGetAuditLogsQuery({
        text: debouncedText,
        action,
        outcome,
        from,
        page,
        size,
    });

    const selected = data?.items.find((entry) => entry.id === selectedId) ?? null;

    function refresh() {
        const next = startOf(range);

        if (next === from) {
            refetch(); // "All time" has no start, so the same query is asked again
        } else {
            setFrom(next); // a new start asks a new query
        }
    }

    return (
        <div className="grid items-start gap-6 xl:grid-cols-[minmax(0,1fr)_22rem]">
            <Card>
                <div className="grid gap-3 p-4 md:grid-cols-2 2xl:grid-cols-[1fr_11rem_11rem_11rem_auto]">
                    <SearchInput
                        aria-label="Search the audit log"
                        placeholder="Search actor or subject"
                        value={text}
                        onChange={(event) => {
                            setText(event.target.value);
                            setPage(1);
                        }}
                    />

                    <Select
                        aria-label="Filter by action"
                        value={action}
                        onChange={(event) => {
                            setAction(event.target.value);
                            setPage(1);
                        }}
                    >
                        <option value="">All actions</option>
                        {auditActions.map((name) => (
                            <option key={name} value={name}>
                                {name}
                            </option>
                        ))}
                    </Select>

                    <Select
                        aria-label="Filter by outcome"
                        value={outcome}
                        onChange={(event) => {
                            setOutcome(event.target.value);
                            setPage(1);
                        }}
                    >
                        <option value="">Any outcome</option>
                        <option value="Success">Success</option>
                        <option value="Failure">Failure</option>
                        <option value="Denied">Denied</option>
                    </Select>

                    <Select
                        aria-label="Date range"
                        value={range}
                        onChange={(event) => {
                            const next = event.target.value as Range;

                            setRange(next);
                            setFrom(startOf(next));
                            setPage(1);
                        }}
                    >
                        {Object.entries(ranges).map(([key, { label }]) => (
                            <option key={key} value={key}>
                                {label}
                            </option>
                        ))}
                    </Select>

                    <Button variant="secondary" onClick={refresh} loading={isFetching && !isLoading}>
                        <RefreshCw className="h-4 w-4" aria-hidden="true" />
                        Refresh
                    </Button>
                </div>

                {isLoading && (
                    <div className="flex justify-center border-t border-line py-16 text-brand-700">
                        <Spinner className="h-7 w-7" />
                    </div>
                )}

                {isError && (
                    <div className="border-t border-line p-6">
                        <Alert
                            tone="error"
                            title="The audit log could not be loaded."
                            action={
                                <button type="button" onClick={() => refetch()} className="font-semibold underline">
                                    Try again
                                </button>
                            }
                        >
                            {toApiError(error).title}
                        </Alert>
                    </div>
                )}

                {data && (
                    <>
                        {data.items.length === 0 ? (
                            <p className="border-t border-line px-6 py-16 text-center text-slate-500">
                                No entries match your filters.
                            </p>
                        ) : (
                            <div className={isFetching ? 'opacity-60 transition-opacity' : 'transition-opacity'}>
                                <Table>
                                    <thead>
                                        <tr>
                                            <Th>Time</Th>
                                            <Th>Actor</Th>
                                            <Th>Action</Th>
                                            <Th>Subject</Th>
                                            <Th>Outcome</Th>
                                        </tr>
                                    </thead>

                                    <tbody>
                                        {data.items.map((entry) => {
                                            const actor = actorLabel(entry);
                                            const subject = subjectLabel(entry, parseDetails(entry.detailsJson));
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
                                                    className={`cursor-pointer border-t border-line outline-none focus-visible:ring-2 focus-visible:ring-inset focus-visible:ring-brand-600 ${active ? 'bg-brand-50' : 'hover:bg-slate-50'
                                                        }`}
                                                >
                                                    <Td className="whitespace-nowrap">{formatDateTime(entry.occurredAt)}</Td>

                                                    <Td>
                                                        <p className="font-semibold">{actor.name}</p>
                                                        {actor.email && <p className="text-xs text-slate-500">{actor.email}</p>}
                                                    </Td>

                                                    <Td>
                                                        <span className="font-mono text-xs text-teal-800">{entry.action}</span>
                                                    </Td>

                                                    <Td>
                                                        <span className="block max-w-[14rem] truncate" title={subject}>
                                                            {subject}
                                                        </span>
                                                    </Td>

                                                    <Td>
                                                        <Badge tone={outcomeTone(entry.outcome)}>{entry.outcome}</Badge>
                                                    </Td>
                                                </tr>
                                            );
                                        })}
                                    </tbody>
                                </Table>
                            </div>
                        )}

                        <Pager
                            page={data.page}
                            size={data.size}
                            totalCount={data.totalCount}
                            itemCount={data.items.length}
                            sizes={[25, 50, 100]}
                            onPageChange={setPage}
                            onSizeChange={(newSize) => {
                                setSize(newSize);
                                setPage(1);
                            }}
                        />
                    </>
                )}
            </Card>

            <div className="xl:sticky xl:top-6">
                <AuditDetailPanel entry={selected} />
            </div>
        </div>
    );
}