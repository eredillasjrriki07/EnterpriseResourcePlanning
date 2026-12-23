'use client';

import { useState } from 'react';
import { toApiError } from '@/lib/api/errors';
import {
    useDownloadAttachmentMutation,
    useGetAttachmentsQuery,
    useRemoveAttachmentMutation,
    useUpdateAttachmentMutation,
    useUploadAttachmentMutation,
    type AttachmentOwner,
} from '@/lib/api/filesApi';
import type { Attachment } from '@/lib/api/masterDataTypes';
import { formatDateTime } from '@/lib/format';
import { usePermissions } from '@/lib/hooks/usePermissions';
import { useToast } from '@/lib/hooks/useToast';
import { MasterDataPermissions as P } from '@/lib/permissions';
import { FileField } from '@/components/ui/FileField';
import { FormDialog } from '@/components/ui/FormDialog';
import { TextField } from '@/components/ui/TextField';
import { CollectionPanel } from './CollectionPanel';
import { FormError } from './FormError';
import { LoadError } from './Loading';
import { formatSize, orNull } from './text';
import { useReload } from './useReload';
import { useSubmit } from './useSubmit';

// The API checks both again
export const MAX_ATTACHMENT_BYTES = 25 * 1024 * 1024;
const ACCEPT = '.pdf,.jpg,.jpeg,.png,.webp,.txt,.csv,.docx,.xlsx';

export function AttachmentsPanel(owner: AttachmentOwner) {
    const { can } = usePermissions();

    return can(P.AttachmentsView) ? <Attachments {...owner} canManage={can(P.AttachmentsManage)} /> : null;
}

function Attachments({ canManage, ownerType, ownerId }: AttachmentOwner & { canManage: boolean }) {
    const toast = useToast();
    const { data = [], isError, error, refetch } = useGetAttachmentsQuery({ ownerType, ownerId });
    const [download] = useDownloadAttachmentMutation();
    const [remove] = useRemoveAttachmentMutation();
    const [open, setOpen] = useState<Attachment | 'new' | null>(null);

    if (isError) return <LoadError what="The attachments" error={error} onRetry={refetch} />;

    async function onDownload(file: Attachment) {
        try {
            await download({ id: file.id, fileName: file.fileName }).unwrap();
        } catch (err) {
            toast.error(toApiError(err).title);
        }
    }

    return (
        <>
            <CollectionPanel
                title="Attachments"
                rows={data}
                empty="No files yet."
                nameOf={(file) => file.fileName}
                addLabel="Upload file"
                onAdd={canManage ? () => setOpen('new') : undefined}
                onEdit={canManage ? setOpen : undefined}
                onRemove={canManage ? (file) => remove(file.id).unwrap() : undefined}
                columns={[
                    {
                        header: 'File',
                        cell: (file) => (
                            <>
                                <button
                                    type="button"
                                    onClick={() => onDownload(file)}
                                    className="break-all text-left font-semibold text-brand-700 hover:underline"
                                >
                                    {file.fileName}
                                </button>
                                {file.description && <span className="block text-slate-500">{file.description}</span>}
                            </>
                        ),
                    },
                    { header: 'Size', cell: (file) => formatSize(file.sizeBytes) },
                    { header: 'Uploaded', cell: (file) => formatDateTime(file.uploadedAt) },
                ]}
            />

            {open === 'new' && <UploadDialog ownerType={ownerType} ownerId={ownerId} onClose={() => setOpen(null)} />}
            {open && open !== 'new' && <DescriptionDialog file={open} onClose={() => setOpen(null)} />}
        </>
    );
}

function UploadDialog({ onClose, ...owner }: AttachmentOwner & { onClose: () => void }) {
    const [upload] = useUploadAttachmentMutation();
    const { submit, busy, error } = useSubmit();
    const [file, setFile] = useState<File | null>(null);
    const [description, setDescription] = useState('');

    const tooLarge = file !== null && file.size > MAX_ATTACHMENT_BYTES;

    async function onSubmit() {
        if (!file) return;

        if (await submit(() => upload({ ...owner, file, description: description.trim() }).unwrap(), 'File uploaded.')) {
            onClose();
        }
    }

    return (
        <FormDialog
            title="Upload a file"
            submitLabel="Upload"
            loading={busy}
            disabled={!file || tooLarge}
            onSubmit={onSubmit}
            onClose={onClose}
        >
            <FormError error={error} />

            <FileField
                label="File"
                accept={ACCEPT}
                onChange={setFile}
                error={tooLarge ? 'The file is larger than 25 MB.' : undefined}
                hint="PDF, image, text, CSV, Word or Excel, up to 25 MB."
            />

            <TextField label="Description" value={description} onChange={(e) => setDescription(e.target.value)} />
        </FormDialog>
    );
}

function DescriptionDialog({ file, onClose }: { file: Attachment; onClose: () => void }) {
    const [update] = useUpdateAttachmentMutation();
    const reload = useReload('Attachments', onClose);
    const { submit, busy, error } = useSubmit();
    const [description, setDescription] = useState(file.description ?? '');

    async function onSubmit() {
        const saved = await submit(
            () => update({ id: file.id, description: orNull(description), version: file.version }).unwrap(),
            'Saved.',
        );

        if (saved) onClose();
    }

    return (
        <FormDialog title={`Edit ${file.fileName}`} submitLabel="Save changes" loading={busy} onSubmit={onSubmit} onClose={onClose}>
            <FormError error={error} onReload={reload} />
            <TextField label="Description" value={description} onChange={(e) => setDescription(e.target.value)} />
        </FormDialog>
    );
}
