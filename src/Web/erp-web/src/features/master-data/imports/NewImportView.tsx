'use client';

import { nanoid } from '@reduxjs/toolkit';
import { useRouter } from 'next/navigation';
import { useState, type FormEvent } from 'react';
import { usePreviewImportMutation } from '@/lib/api/filesApi';
import type { ImportEntityKind } from '@/lib/api/masterDataTypes';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { MasterDataPermissions } from '@/lib/permissions';
import { PageHeader } from '@/components/layout/PageHeader';
import { Button, ButtonLink } from '@/components/ui/Button';
import { Card } from '@/components/ui/Card';
import { FileField } from '@/components/ui/FileField';
import { PlaceholderPanel } from '@/components/ui/PlaceholderPanel';
import { Select } from '@/components/ui/Select';
import { FormError } from '../shared/FormError';
import { useSubmit } from '../shared/useSubmit';
import { importKinds } from './importText';

const MAX_IMPORT_BYTES = 5 * 1024 * 1024; // the API checks it again

export function NewImportView() {
    const router = useRouter();
    const { can } = usePermissions();
    const [preview] = usePreviewImportMutation();
    const { submit, busy, error } = useSubmit();

    const kinds = (Object.keys(importKinds) as ImportEntityKind[]).filter((kind) => can(importKinds[kind].permission));

    const [chosenKind, setChosenKind] = useState<ImportEntityKind | null>(null);
    const [file, setFile] = useState<File | null>(null);
    // One key for each file and kind: sending the same thing twice gives the same import, and not two
    const [idempotencyKey, setIdempotencyKey] = useState(() => nanoid());

    const entityKind = chosenKind ?? kinds[0];

    if (!entityKind) {
        return (
            <PlaceholderPanel title="You can't import anything">
                Ask an administrator for the permission to import partners or items.
            </PlaceholderPanel>
        );
    }

    const { required, optional } = importKinds[entityKind];
    const tooLarge = file !== null && file.size > MAX_IMPORT_BYTES;

    async function onSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        if (!file) return;

        let id = '';

        const sent = await submit(async () => {
            id = (await preview({ entityKind, file, idempotencyKey }).unwrap()).id;
        });

        // Someone who may import but not see the imports would only get "no access" on the next page
        if (sent) router.push(can(MasterDataPermissions.ImportsView) ? `/master-data/imports/${id}` : '/master-data');
    }

    return (
        <>
            <PageHeader
                breadcrumb={[{ label: 'Imports', href: '/master-data/imports' }, { label: 'New import' }]}
                title="New import"
                description="The file is only checked now. You decide on the next page if it is imported."
            />

            <Card className="max-w-3xl p-6">
                <form onSubmit={onSubmit} className="space-y-6">
                    <FormError error={error} />

                    <Select
                        label="What is in the file"
                        value={entityKind}
                        onChange={(e) => {
                            setChosenKind(e.target.value as ImportEntityKind);
                            setIdempotencyKey(nanoid());
                        }}
                    >
                        {kinds.map((kind) => (
                            <option key={kind} value={kind}>
                                {importKinds[kind].label}
                            </option>
                        ))}
                    </Select>

                    <FileField
                        label="CSV file"
                        accept=".csv,text/csv"
                        hint="UTF-8, separated by commas, up to 5 MB and 5,000 rows."
                        error={tooLarge ? 'The file is larger than 5 MB.' : undefined}
                        onChange={(next) => {
                            setFile(next);
                            setIdempotencyKey(nanoid());
                        }}
                    />

                    <div className="rounded-lg bg-slate-100 p-4 text-sm">
                        <p className="font-semibold">Columns in the first row</p>
                        <p className="mt-2 text-slate-500">
                            Required: <span className="font-mono text-xs text-ink-900">{required.join(', ')}</span>
                        </p>
                        <p className="mt-1 text-slate-500">
                            Optional: <span className="font-mono text-xs text-ink-900">{optional.join(', ')}</span>
                        </p>
                        {entityKind === 'Item' && (
                            <p className="mt-1 text-slate-500">
                                For an attribute, use its code after “attr:”, for example attr:COLOR.
                            </p>
                        )}
                    </div>

                    <div className="flex justify-end gap-3 border-t border-line pt-6">
                        <ButtonLink href="/master-data/imports" variant="secondary">
                            Cancel
                        </ButtonLink>
                        <Button type="submit" loading={busy} disabled={!file || tooLarge}>
                            Check the file
                        </Button>
                    </div>
                </form>
            </Card>
        </>
    );
}
