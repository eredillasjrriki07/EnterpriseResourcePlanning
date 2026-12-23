import { api } from './api';
import type { MasterDataAuditItem } from './masterDataTypes';
import type { PagedResult } from './types';

export interface MasterDataAuditQuery {
    subjectType?: string;
    subjectId?: string;
    action?: string;
    from?: string; // ISO date and time
    page: number;
    size: number;
}

export const masterDataAuditApi = api.injectEndpoints({
    endpoints: (build) => ({
        // The API sorts newest first. Almost every change adds an entry, so an answer is never kept.
        getMasterDataAudit: build.query<PagedResult<MasterDataAuditItem>, MasterDataAuditQuery>({
            query: (params) => ({ url: '/master-data/audit-history', params }),
            keepUnusedDataFor: 0,
        }),
    }),
});

export const { useGetMasterDataAuditQuery } = masterDataAuditApi;
