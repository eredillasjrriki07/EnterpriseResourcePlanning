import { api } from './api';
import type { AuditLogItem, PagedResult } from './types';

export interface AuditQuery {
    text?: string;
    action?: string;
    outcome?: string;
    from?: string; // ISO date and time
    page: number;
    size: number;
}

export const auditApi = api.injectEndpoints({
    endpoints: (build) => ({
        getAuditLogs: build.query<PagedResult<AuditLogItem>, AuditQuery>({
            // Empty values are left out of the address. The API sorts newest first.
            query: ({ text, action, outcome, from, page, size }) => ({
                url: '/audit-logs',
                params: {
                    text: text || undefined,
                    action: action || undefined,
                    outcome: outcome || undefined,
                    from,
                    page,
                    size,
                },
            }),
            providesTags: ['Audit'],
        }),
    }),
});

export const { useGetAuditLogsQuery } = auditApi;