import type { ImportBatchStatus, ImportEntityKind, ImportRowOutcome } from '@/lib/api/masterDataTypes';
import { MasterDataPermissions as P } from '@/lib/permissions';

type Tone = 'blue' | 'green' | 'amber' | 'red' | 'gray';

export const importKinds: Record<
    ImportEntityKind,
    { label: string; permission: string; required: string[]; optional: string[] }
> = {
    BusinessPartner: {
        label: 'Business partners',
        permission: P.BusinessPartnersImport,
        required: ['LegalName', 'PartyType'],
        optional: [
            'DisplayName', 'ExternalReference', 'Notes', 'Roles', 'Email', 'Phone', 'TaxId', 'TaxIdCountry',
            'AddressType', 'AddressLine1', 'AddressLine2', 'City', 'AdminArea', 'PostalCode', 'CountryCode',
        ],
    },
    Item: {
        label: 'Items',
        permission: P.ItemsImport,
        required: ['Name', 'ItemType'],
        optional: [
            'ItemCode', 'Description', 'CategoryCode', 'BaseUom', 'SalesUom', 'PurchaseUom', 'IsSellable',
            'IsPurchasable', 'Gtin', 'Barcode', 'attr:CODE',
        ],
    },
};

export const statusText: Record<ImportBatchStatus, { label: string; tone: Tone }> = {
    Uploaded: { label: 'Uploaded', tone: 'gray' },
    Validated: { label: 'Ready to import', tone: 'blue' },
    Committed: { label: 'Imported', tone: 'green' },
    Cancelled: { label: 'Cancelled', tone: 'gray' },
    Failed: { label: 'Failed', tone: 'red' },
};

export const outcomeTones: Record<ImportRowOutcome, Tone> = {
    Created: 'green',
    Updated: 'blue',
    Skipped: 'amber',
    Failed: 'red',
};
