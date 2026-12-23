import { buildDetailView, parseDetails, shortId, SYSTEM_ACTOR_ID } from '@/features/audit/auditFormat';
import type { MasterDataAuditItem } from '@/lib/api/masterDataTypes';
import { label } from '../shared/text';

// The kinds of record in the audit history
export const auditSubjects = [
    'BusinessPartner',
    'PartyRelationship',
    'Item',
    'SupplierItemReference',
    'ItemCategory',
    'AttributeDefinition',
    'UomClass',
    'UnitOfMeasure',
    'UomConversion',
    'Attachment',
    'ImportBatch',
    'Export',
] as const;

export function actorName(entry: MasterDataAuditItem): string {
    if (entry.actorId === null || entry.actorId === SYSTEM_ACTOR_ID) return 'System';

    return entry.actorName ?? shortId(entry.actorId);
}

export function subjectName(entry: MasterDataAuditItem): string {
    const kind = label(entry.subjectType);

    return entry.subjectId ? `${kind} ${shortId(entry.subjectId)}` : kind;
}

// The page of the record, if it has one
export function subjectHref(entry: MasterDataAuditItem): string | null {
    if (!entry.subjectId) return null;

    switch (entry.subjectType) {
        case 'BusinessPartner':
            return `/master-data/business-partners/${entry.subjectId}`;
        case 'Item':
            return `/master-data/items/${entry.subjectId}`;
        case 'ImportBatch':
            return `/master-data/imports/${entry.subjectId}`;
        case 'ItemCategory':
            return `/master-data/item-categories?id=${entry.subjectId}`;
        case 'AttributeDefinition':
            return `/master-data/category-attributes?id=${entry.subjectId}`;
        case 'UomClass':
            return `/master-data/units-of-measure?id=${entry.subjectId}`;
        default:
            return null;
    }
}

// "UnitOfMeasureChanged" becomes "Unit of measure changed"
export function actionName(action: string): string {
    const words = action.replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase();

    return words.charAt(0).toUpperCase() + words.slice(1);
}

export function detailRows(entry: MasterDataAuditItem): { label: string; value: string }[] {
    const view = buildDetailView(entry.action, parseDetails(entry.detailsJson));

    return view.kind === 'rows' ? view.rows : [];
}
