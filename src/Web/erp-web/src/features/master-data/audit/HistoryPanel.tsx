'use client';

import { useState } from 'react';
import { useGetMasterDataAuditQuery } from '@/lib/api/masterDataAuditApi';
import { formatDateTime } from '@/lib/format';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions } from '@/lib/permissions';
import { Button } from '@/components/ui/Button';
import { Panel } from '@/components/ui/Panel';
import { LoadError, Loading } from '../shared/Loading';
import { actionName, actorName } from './describe';

interface HistoryPanelProps {
    subjectType: string;
    subjectId: string;
    version: string; // a new version of the record means there is new history
}

export function HistoryPanel({ version, ...props }: HistoryPanelProps) {
    const { can } = usePermissions();

    return can(MasterDataPermissions.AuditView) ? <History key={version} {...props} /> : null;
}

function History({ subjectType, subjectId }: Omit<HistoryPanelProps, 'version'>) {
    const [size, setSize] = useState(10);

    const { data, isFetching, isError, error, refetch } = useGetMasterDataAuditQuery(
        { subjectType, subjectId, page: 1, size },
        { refetchOnMountOrArgChange: true },
    );

    return (
        <Panel title="History">
            {isError && <LoadError what="The history" error={error} onRetry={refetch} />}
            {!data && !isError && <Loading />}

            {data && (
                <ol className="space-y-4 text-sm">
                    {data.items.map((entry) => (
                        <li key={entry.id}>
                            <p className="font-semibold text-ink-900">{actionName(entry.action)}</p>
                            <p className="text-slate-500">
                                {actorName(entry)} · {formatDateTime(entry.occurredAt)}
                            </p>
                        </li>
                    ))}

                    {data.items.length === 0 && <li className="text-slate-500">Nothing yet.</li>}
                </ol>
            )}

            {data && data.totalCount > data.items.length && size < 100 && (
                <Button variant="secondary" size="sm" className="mt-5" loading={isFetching} onClick={() => setSize(100)}>
                    Show more
                </Button>
            )}
        </Panel>
    );
}
