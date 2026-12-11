import type { ReactNode } from 'react';
import type { AuditLogItem } from '@/lib/api/types';
import { describeUserAgent } from '@/lib/userAgent';
import { Badge } from '@/components/ui/Badge';
import { Card } from '@/components/ui/Card';
import {
    actorLabel,
    buildDetailView,
    formatFullDateTime,
    outcomeTone,
    parseDetails,
    subjectLabel,
} from './auditFormat';

function Row({ label, children }: { label: string; children: ReactNode }) {
    return (
        <div className="flex items-start justify-between gap-4 border-t border-line py-3 first:border-t-0 first:pt-0 last:pb-0">
            <dt className="shrink-0 text-slate-500">{label}</dt>
            <dd className="min-w-0 break-words text-right font-medium">{children}</dd>
        </div>
    );
}

export function AuditDetailPanel({ entry }: { entry: AuditLogItem | null }) {
    if (!entry) {
        return (
            <Card className="p-6 text-sm text-slate-500">Select an entry in the list to see its details.</Card>
        );
    }

    const details = parseDetails(entry.detailsJson);
    const actor = actorLabel(entry);
    const subject = subjectLabel(entry, details);
    const view = buildDetailView(entry.action, details);

    return (
        <Card className="overflow-hidden">
            <div className="border-b border-line px-6 py-4">
                <p className="font-mono text-xs text-teal-800">{entry.action}</p>
                <h2 className="mt-1 break-words text-lg font-bold">{subject}</h2>
            </div>

            <div className="p-6">
                <dl className="text-sm">
                    <Row label="Time">{formatFullDateTime(entry.occurredAt)}</Row>

                    <Row label="Actor">
                        {actor.name}
                        {actor.email && <span className="block text-xs font-normal text-slate-500">{actor.email}</span>}
                    </Row>

                    <Row label="Outcome">
                        <Badge tone={outcomeTone(entry.outcome)}>{entry.outcome}</Badge>
                    </Row>

                    <Row label="IP address">
                        <span className="font-mono text-xs">{entry.ipAddress ?? '—'}</span>
                    </Row>

                    <Row label="Browser">{entry.userAgent ? describeUserAgent(entry.userAgent) : '—'}</Row>

                    <Row label="Correlation id">
                        <span className="break-all font-mono text-xs">{entry.correlationId ?? '—'}</span>
                    </Row>
                </dl>

                {view.kind === 'diff' && (
                    <div className="mt-6">
                        <h3 className="text-sm font-bold">Changes</h3>

                        <div className="mt-2 space-y-1 rounded-lg bg-slate-100 p-3 font-mono text-xs">
                            {view.added.map((code) => (
                                <div key={`+${code}`} className="rounded bg-emerald-100 px-2 py-1 text-emerald-900">
                                    + {code}
                                </div>
                            ))}

                            {view.removed.map((code) => (
                                <div key={`-${code}`} className="rounded bg-red-100 px-2 py-1 text-red-800">
                                    - {code}
                                </div>
                            ))}

                            {view.added.length === 0 && view.removed.length === 0 && (
                                <div className="px-2 py-1 text-slate-500">No difference.</div>
                            )}
                        </div>

                        <p className="mt-2 text-xs text-slate-500">
                            Permissions added to the role start with a plus. Removed ones start with a minus.
                        </p>
                    </div>
                )}

                {view.kind === 'rows' && (
                    <div className="mt-6">
                        <h3 className="text-sm font-bold">Details</h3>

                        <dl className="mt-2 text-sm">
                            {view.rows.map((row) => (
                                <Row key={row.label} label={row.label}>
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