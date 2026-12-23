import { formatDate } from '@/lib/format';

// What the API's names look like on screen
const labels: Record<string, string> = {
    // Addresses, contacts, identifiers, relationships
    RemitTo: 'Remit to',
    TaxId: 'Tax ID',
    Vat: 'VAT',
    CompanyRegistration: 'Company registration',
    NationalId: 'National ID',
    ContactFor: 'Contact for',
    ParentOrganization: 'Parent organization',
    BillTo: 'Bill to',
    ShipTo: 'Ship to',
    // Items
    NonStock: 'Non-stock',
    Gtin: 'GTIN',
    ManufacturerPartNumber: 'Manufacturer part number',
    // Attributes
    Boolean: 'Yes / no',
    Lookup: 'List of values',
    // Records
    BusinessPartner: 'Business partner',
    PartyRelationship: 'Partner relationship',
    SupplierItemReference: 'Supplier item reference',
    ItemCategory: 'Item category',
    AttributeDefinition: 'Attribute',
    UomClass: 'Unit class',
    UnitOfMeasure: 'Unit of measure',
    UomConversion: 'Unit conversion',
    ImportBatch: 'Import',
};

export function label(name: string): string {
    return labels[name] ?? name;
}

// An empty box means "no value", and the API wants null for that
export function orNull(text: string): string | null {
    return text.trim() || null;
}

export function upperOrNull(text: string): string | null {
    return orNull(text)?.toUpperCase() ?? null;
}

// Today as the browser sees it, for example "2026-12-31"
export function today(now = new Date()): string {
    const two = (value: number) => String(value).padStart(2, '0');

    return `${now.getFullYear()}-${two(now.getMonth() + 1)}-${two(now.getDate())}`;
}

// A day has no time. Without "T00:00:00" the browser reads it as UTC and may show the day before.
export function formatDay(day: string | null, empty = '—'): string {
    return day ? formatDate(`${day}T00:00:00`) : empty;
}

export function formatPeriod(from: string | null, to: string | null): string {
    if (from && to) return `${formatDay(from)} to ${formatDay(to)}`;
    if (from) return `From ${formatDay(from)}`;
    if (to) return `Until ${formatDay(to)}`;
    return 'Always';
}

export function formatSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${Math.round(bytes / 1024)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
}

// 12/1 is "12", 1000/3 is "1000/3"
export function formatFactor(numerator: number, denominator: number): string {
    return denominator === 1 ? String(numerator) : `${numerator}/${denominator}`;
}
