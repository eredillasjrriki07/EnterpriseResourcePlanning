'use client';

import { useParams } from 'next/navigation';
import { useState } from 'react';
import { useCancelImportMutation, useCommitImportMutation, useGetImportQuery } from '@/lib/api/filesApi';
import type { ImportBatch } from '@/lib/api/masterDataTypes';
import { formatDateTime } from '@/lib/format';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { Breadcrumb } from '@/components/layout/Breadcrumb';
import { Alert } from '@/components/ui/Alert';
import { Badge } from '@/components/ui/Badge';
import { Button } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { Checkbox } from '@/components/ui/Checkbox';
import { ConfirmDialog } from '@/components/ui/ConfirmDialog';
import { Pager } from '@/components/ui/Pager';
import { Panel } from '@/components/ui/Panel';
import { Table, Td, Th, Tr } from '@/components/ui/Table';
import { FormError } from '../shared/FormError';
import { Loading } from '../shared/Loading';
import { RecordMissing } from '../shared/RecordMissing';
import { useSubmit } from '../shared/useSubmit';
import { importKinds, outcomeTones, statusText } from './importText';

const list = { label: 'Imports', href: '/master-data/imports' };

export function ImportDetailView() {
    const { id } = useParams<{ id: string }>();
    const { can } = usePermissions();
    const { currentData: batch, isError, error, refetch } = useGetImportQuery(id);
    const [commit] = useCommitImportMutation();
    const [cancel] = useCancelImportMutation();
    const { submit, busy, error: actionError } = useSubmit();

    const [confirming, setConfirming] = useState<'commit' | 'cancel' | null>(null);
    const [skipPossibleDuplicates, setSkipPossibleDuplicates] = useState(false);

    if (!batch) {
        return isError ? <RecordMissing what="import" back={list} error={error} onRetry={refetch} /> : <Loading />;
    }

    const waiting = batch.status === 'Validated';
    const kind = importKinds[batch.entityKind];
    const good = batch.totalRows - batch.failedCount;
    const status = statusText[batch.status];

    async function run(action: () => Promise<unknown>, success: string) {
        await submit(action, success);
        setConfirming(null);
    }

    return (
        <>
            <Breadcrumb items={[list, { label: batch.fileName }]} />

            <div className="mb-6 flex flex-wrap items-start justify-between gap-4">
                <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-3">
                        <h1 className="min-w-0 break-all text-3xl font-bold tracking-tight">{batch.fileName}</h1>
                        <Badge tone={status.tone}>{status.label}</Badge>
                    </div>
                    <p className="text-slate-500">
                        {kind.label} · uploaded {formatDateTime(batch.createdAt)}
                        {batch.committedAt && ` · imported ${formatDateTime(batch.committedAt)}`}
                    </p>
                </div>

                {waiting && (
                    <div className="flex flex-wrap gap-3">
                        {can(kind.permission) && (
                            <Button variant="secondary" onClick={() => setConfirming('cancel')}>
                                Cancel import
                            </Button>
                        )}
                        {can(P.ImportsCommit) && can(kind.permission) && good > 0 && (
                            <Button onClick={() => setConfirming('commit')}>
                                Import {good} {good === 1 ? 'row' : 'rows'}
                            </Button>
                        )}
                    </div>
                )}
            </div>

            <div className="space-y-6">
                <FormError error={actionError} />

                {waiting && (
                    <Alert tone={batch.failedCount > 0 ? 'warning' : 'info'} title="Nothing has been saved yet">
                        {batch.failedCount > 0
                            ? 'The rows with errors will be left out. To import them too, cancel this import, correct the file and upload it again.'
                            : 'Every row is correct. Import the file to save it.'}
                    </Alert>
                )}

                <dl className="grid gap-4 sm:grid-cols-4">
                    {[
                        ['Rows', batch.totalRows],
                        [waiting ? 'To create' : 'Created', batch.createdCount],
                        ['Skipped', batch.skippedCount],
                        ['With errors', batch.failedCount],
                    ].map(([label, count]) => (
                        <Card key={label} className="p-5">
                            <dt className="text-sm text-slate-500">{label}</dt>
                            <dd className="mt-1 text-2xl font-bold">{count}</dd>
                        </Card>
                    ))}
                </dl>

                <RowsPanel rows={batch.rows} />
            </div>

            <ConfirmDialog
                open={confirming === 'commit'}
                title={`Import ${good} ${good === 1 ? 'row' : 'rows'}?`}
                confirmLabel="Import"
                loading={busy}
                onConfirm={() =>
                    run(() => commit({ id: batch.id, skipPossibleDuplicates }).unwrap(), 'The file was imported.')
                }
                onCancel={() => setConfirming(null)}
            >
                <span className="block">The rows are checked once more and saved. This cannot be undone.</span>

                {batch.entityKind === 'BusinessPartner' && (
                    <Checkbox
                        className="mt-4"
                        label="Skip possible duplicates"
                        hint="Leave out partners that look like one you already have."
                        checked={skipPossibleDuplicates}
                        onChange={(e) => setSkipPossibleDuplicates(e.target.checked)}
                    />
                )}
            </ConfirmDialog>

            <ConfirmDialog
                open={confirming === 'cancel'}
                title="Cancel this import?"
                confirmLabel="Cancel import"
                tone="danger"
                loading={busy}
                onConfirm={() => run(() => cancel(batch.id).unwrap(), 'The import was cancelled.')}
                onCancel={() => setConfirming(null)}
            >
                Nothing from the file is saved. You can upload it again later.
            </ConfirmDialog>
        </>
    );
}

// A file can have 5,000 rows, so the browser gets them in pages too
function RowsPanel({ rows }: { rows: ImportBatch['rows'] }) {
    const [onlyProblems, setOnlyProblems] = useState(false);
    const [page, setPage] = useState(1);
    const [size, setSize] = useState(25);

    const shown = onlyProblems ? rows.filter((row) => row.outcome === 'Failed' || row.outcome === 'Skipped') : rows;
    const current = Math.min(page, Math.max(1, Math.ceil(shown.length / size)));
    const visible = shown.slice((current - 1) * size, current * size);

    return (
        <Panel
            title="Rows"
            flush
            action={
                <Checkbox
                    label="Only problems"
                    checked={onlyProblems}
                    onChange={(e) => {
                        setOnlyProblems(e.target.checked);
                        setPage(1);
                    }}
                />
            }
        >
            {visible.length === 0 ? (
                <p className="p-6 text-sm text-slate-500">No rows to show.</p>
            ) : (
                <Table>
                    <thead>
                        <tr>
                            <Th className="w-20">Row</Th>
                            <Th>Record</Th>
                            <Th>Result</Th>
                            <Th>Message</Th>
                        </tr>
                    </thead>
                    <tbody>
                        {visible.map((row) => (
                            <Tr key={row.rowNumber}>
                                <Td>{row.rowNumber}</Td>
                                <Td className="font-semibold">{row.naturalKey ?? '—'}</Td>
                                <Td>
                                    <Badge tone={outcomeTones[row.outcome]}>{row.outcome}</Badge>
                                </Td>
                                <Td>{row.message ?? '—'}</Td>
                            </Tr>
                        ))}
                    </tbody>
                </Table>
            )}

            <Pager
                page={current}
                size={size}
                totalCount={shown.length}
                itemCount={visible.length}
                onPageChange={setPage}
                onSizeChange={(next) => {
                    setSize(next);
                    setPage(1);
                }}
            />
        </Panel>
    );
}
