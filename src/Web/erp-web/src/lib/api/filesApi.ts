import type { FetchArgs, FetchBaseQueryError } from '@reduxjs/toolkit/query';
import { fileNameFrom, saveFile } from '@/lib/download';
import { api } from './api';
import type {
    Attachment,
    AttachmentOwnerType,
    CreatedResponse,
    ImportBatch,
    ImportBatchListItem,
    ImportBatchStatus,
    ImportEntityKind,
} from './masterDataTypes';
import { whenOk } from './tags';
import type { PagedResult } from './types';

export type ExportResource = 'business-partners' | 'items' | 'item-categories' | 'units-of-measure';

export interface AttachmentOwner {
    ownerType: AttachmentOwnerType;
    ownerId: string;
}

// The file as a Blob, or the error body as JSON
async function blobOrProblem(response: Response): Promise<unknown> {
    return response.ok ? response.blob() : response.json();
}

// Downloads and saves a file. The Blob never goes into the store, because the store may only hold plain data.
async function download(
    fetchWithBQ: (args: FetchArgs) => unknown,
    args: FetchArgs,
    fallbackName: string,
): Promise<{ data: null } | { error: FetchBaseQueryError }> {
    const result = (await fetchWithBQ({ ...args, responseHandler: blobOrProblem, cache: 'no-store' })) as {
        data?: unknown;
        error?: FetchBaseQueryError;
        meta?: { response?: Response };
    };

    if (result.error) return { error: result.error };

    const name = fileNameFrom(result.meta?.response?.headers.get('Content-Disposition')) ?? fallbackName;

    saveFile(result.data as Blob, name);

    return { data: null };
}

export const filesApi = api.injectEndpoints({
    endpoints: (build) => ({
        // ---------- Attachments ----------

        getAttachments: build.query<Attachment[], AttachmentOwner>({
            query: (owner) => ({ url: '/master-data/attachments', params: { ...owner } }),
            providesTags: ['Attachments'],
        }),

        uploadAttachment: build.mutation<CreatedResponse, AttachmentOwner & { file: File; description: string }>({
            query: ({ ownerType, ownerId, file, description }) => {
                const body = new FormData();

                body.append('ownerType', ownerType);
                body.append('ownerId', ownerId);
                body.append('file', file);
                if (description) body.append('description', description);

                return { url: '/master-data/attachments', method: 'POST', body };
            },
            invalidatesTags: whenOk('Attachments' as const),
        }),

        updateAttachment: build.mutation<void, { id: string; description: string | null; version: string }>({
            query: ({ id, ...body }) => ({ url: `/master-data/attachments/${id}`, method: 'PUT', body }),
            invalidatesTags: whenOk('Attachments' as const),
        }),

        removeAttachment: build.mutation<void, string>({
            query: (id) => ({ url: `/master-data/attachments/${id}`, method: 'DELETE' }),
            invalidatesTags: whenOk('Attachments' as const),
        }),

        downloadAttachment: build.mutation<null, { id: string; fileName: string }>({
            queryFn: ({ id, fileName }, _api, _extra, fetchWithBQ) =>
                download(fetchWithBQ, { url: `/master-data/attachments/${id}/content` }, fileName),
        }),

        // ---------- Exports ----------

        exportFile: build.mutation<null, { resource: ExportResource; filter?: object }>({
            queryFn: ({ resource, filter }, _api, _extra, fetchWithBQ) =>
                download(
                    fetchWithBQ,
                    { url: `/master-data/exports/${resource}`, params: { ...filter } },
                    `${resource}.csv`,
                ),
        }),

        // ---------- Imports ----------

        getImports: build.query<
            PagedResult<ImportBatchListItem>,
            { entityKind?: ImportEntityKind; status?: ImportBatchStatus; page: number; size: number }
        >({
            query: (params) => ({ url: '/master-data/imports', params }),
            providesTags: ['Imports'],
        }),

        getImport: build.query<ImportBatch, string>({
            query: (id) => `/master-data/imports/${id}`,
            providesTags: (_result, _error, id) => [{ type: 'Import', id }],
        }),

        previewImport: build.mutation<
            ImportBatch,
            { entityKind: ImportEntityKind; file: File; idempotencyKey: string }
        >({
            query: ({ entityKind, file, idempotencyKey }) => {
                const body = new FormData();

                body.append('entityKind', entityKind);
                body.append('file', file);

                return {
                    url: '/master-data/imports/preview',
                    method: 'POST',
                    body,
                    headers: { 'Idempotency-Key': idempotencyKey },
                };
            },
            invalidatesTags: whenOk('Imports' as const),
        }),

        commitImport: build.mutation<ImportBatch, { id: string; skipPossibleDuplicates: boolean }>({
            query: ({ id, ...body }) => ({ url: `/master-data/imports/${id}/commit`, method: 'POST', body }),
            invalidatesTags: whenOk('Imports' as const, 'Import' as const, 'Partners' as const, 'Items' as const),
        }),

        cancelImport: build.mutation<void, string>({
            query: (id) => ({ url: `/master-data/imports/${id}/cancel`, method: 'POST' }),
            invalidatesTags: whenOk('Imports' as const, 'Import' as const),
        }),
    }),
});

export const {
    useGetAttachmentsQuery,
    useUploadAttachmentMutation,
    useUpdateAttachmentMutation,
    useRemoveAttachmentMutation,
    useDownloadAttachmentMutation,
    useExportFileMutation,
    useGetImportsQuery,
    useGetImportQuery,
    usePreviewImportMutation,
    useCommitImportMutation,
    useCancelImportMutation,
} = filesApi;
