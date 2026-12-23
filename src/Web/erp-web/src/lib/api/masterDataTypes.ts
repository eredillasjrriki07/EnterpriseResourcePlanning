// Mirrors the Master Data responses. Dates arrive as ISO text, days as "2026-12-31", enums as names.

export type ActiveStatus = 'Active' | 'Inactive';

export interface CreatedResponse {
    id: string;
}

// ---------- Business partners ----------

export type PartyType = 'Organization' | 'Person';
export type RoleType = 'Customer' | 'Supplier';
export type AddressType = 'Registered' | 'Office' | 'Billing' | 'Shipping' | 'RemitTo';
export type ContactPointType = 'Email' | 'Phone' | 'Website';
export type ContactPointUsage = 'General' | 'Sales' | 'Purchasing' | 'Billing' | 'Support';
export type PartyIdentifierType = 'TaxId' | 'Vat' | 'CompanyRegistration' | 'NationalId' | 'Other';
export type RelationshipType = 'ContactFor' | 'ParentOrganization' | 'BillTo' | 'ShipTo' | 'RemitTo';

export interface PartnerListItem {
    id: string;
    partnerCode: string;
    legalName: string;
    displayName: string;
    partyType: PartyType;
    status: ActiveStatus;
    enabledRoles: RoleType[];
    updatedAt: string;
}

export interface AddressInput {
    type: AddressType;
    addressee: string | null;
    line1: string;
    line2: string | null;
    line3: string | null;
    city: string;
    adminArea: string | null;
    postalCode: string | null;
    countryCode: string;
    deliveryInstructions: string | null;
    validFrom: string | null;
    validTo: string | null;
    isDefault: boolean;
}

export interface ContactPointInput {
    type: ContactPointType;
    value: string;
    usage: ContactPointUsage;
    isPreferred: boolean;
    validFrom: string | null;
    validTo: string | null;
}

export interface IdentifierInput {
    type: PartyIdentifierType;
    issuingCountry: string;
    value: string; // masked by the API, unless the person may edit partners
    validFrom: string | null;
    validTo: string | null;
}

export type PartnerAddress = AddressInput & { id: string };
export type PartnerContactPoint = ContactPointInput & { id: string };
export type PartnerIdentifier = IdentifierInput & { id: string };

export interface PartnerRole {
    roleType: RoleType;
    status: 'Enabled' | 'Disabled';
    activatedAt: string;
    deactivatedAt: string | null;
}

export interface PartnerRelationship {
    id: string;
    type: RelationshipType;
    fromPartyId: string;
    fromPartyName: string;
    toPartyId: string;
    toPartyName: string;
    validFrom: string | null;
    validTo: string | null;
    version: string;
}

// The API leaves out the parts the person may not see
export interface PartnerDetails {
    id: string;
    partnerCode: string;
    partyType: PartyType;
    legalName: string;
    displayName: string;
    status: ActiveStatus;
    notes: string | null;
    externalReference: string | null;
    roles: PartnerRole[];
    customerProfile: {
        defaultBillToAddressId: string | null;
        defaultShipToAddressId: string | null;
        segment: string | null;
    } | null;
    supplierProfile: {
        defaultRemitToAddressId: string | null;
        defaultOrderAddressId: string | null;
        classification: string | null;
    } | null;
    addresses: PartnerAddress[];
    contactPoints: PartnerContactPoint[];
    identifiers: PartnerIdentifier[];
    relationships: PartnerRelationship[];
    createdAt: string;
    updatedAt: string;
    version: string;
}

export interface CreatePartnerRequest {
    partyType: PartyType;
    legalName: string;
    displayName: string | null;
    notes: string | null;
    externalReference: string | null;
    roles: RoleType[];
    duplicateOverrideReason: string | null;
}

export interface DuplicateMatch {
    id: string;
    partnerCode: string;
    displayName: string;
    score: number;
    matchedOn: string[];
}

// Without a partnerId nothing was saved: possible duplicates were found
export interface CreatePartnerResponse {
    partnerId: string | null;
    partnerCode: string | null;
    possibleDuplicates: DuplicateMatch[];
}

// ---------- Items ----------

export type ItemType = 'Stocked' | 'NonStock' | 'Service';
export type ItemIdentifierType = 'Gtin' | 'Barcode' | 'ManufacturerPartNumber' | 'Other';

export interface ItemListItem {
    id: string;
    itemCode: string;
    name: string;
    itemType: ItemType;
    status: ActiveStatus;
    categoryName: string | null;
    baseUomCode: string | null;
    isSellable: boolean;
    isPurchasable: boolean;
    isStockTracked: boolean;
    updatedAt: string;
}

export interface UnitProfile {
    baseUomId: string;
    salesUomId: string | null;
    purchaseUomId: string | null;
    allowedUomIds: string[];
}

export interface ItemConversionInput {
    fromUomId: string;
    toUomId: string;
    numerator: number; // 1 from = numerator / denominator to
    denominator: number;
    label: string | null;
}

export interface ItemIdentifierInput {
    type: ItemIdentifierType;
    value: string;
    scope: string | null;
    isPrimary: boolean;
}

export type ItemConversion = ItemConversionInput & { id: string };
export type ItemIdentifier = ItemIdentifierInput & { id: string };

export interface SupplierReferenceInput {
    supplierItemCode: string;
    supplierDescription: string | null;
    isPreferred: boolean;
    defaultPurchaseUomId: string | null;
    leadTimeDays: number | null;
}

export type SupplierReference = SupplierReferenceInput & {
    id: string;
    supplierPartnerId: string;
    supplierName: string;
    version: string;
};

export interface ItemAttribute {
    attributeDefinitionId: string;
    code: string;
    label: string;
    dataType: AttributeDataType;
    value: string;
}

// Attribute code -> value. null clears it.
export type AttributeValues = Record<string, string | null>;

export interface ItemDetails {
    id: string;
    itemCode: string;
    name: string;
    description: string | null;
    itemType: ItemType;
    status: ActiveStatus;
    categoryId: string | null;
    categoryName: string | null;
    isSellable: boolean;
    isPurchasable: boolean;
    isStockTracked: boolean;
    units: UnitProfile | null;
    conversions: ItemConversion[];
    identifiers: ItemIdentifier[];
    attributes: ItemAttribute[];
    supplierReferences: SupplierReference[];
    createdAt: string;
    updatedAt: string;
    version: string;
}

export interface CreateItemRequest {
    itemCode: string | null; // empty = generated
    name: string;
    description: string | null;
    itemType: ItemType;
    categoryId: string | null;
    isSellable: boolean;
    isPurchasable: boolean;
    units: UnitProfile | null;
    attributes: AttributeValues | null;
}

export interface UpdateItemRequest {
    itemCode: string;
    name: string;
    description: string | null;
    categoryId: string | null;
    isSellable: boolean;
    isPurchasable: boolean;
    attributes: AttributeValues | null; // null = leave them as they are
    version: string;
}

export interface ReactivateItemRequest {
    newCategoryId: string | null;
    units: UnitProfile | null;
    attributes: AttributeValues | null;
}

// ---------- Categories and attributes ----------

export interface CategoryNode {
    id: string;
    categoryCode: string;
    name: string;
    sortOrder: number;
    status: ActiveStatus;
    children: CategoryNode[];
}

export interface CategoryDetails {
    id: string;
    categoryCode: string;
    name: string;
    description: string | null;
    parentCategoryId: string | null;
    sortOrder: number;
    status: ActiveStatus;
    activeItemCount: number;
    version: string;
}

export interface CreateCategoryRequest {
    categoryCode: string | null; // empty = generated
    name: string;
    description: string | null;
    parentCategoryId: string | null;
    sortOrder: number;
}

export type AttributeDataType = 'Text' | 'Number' | 'Boolean' | 'Date' | 'Lookup';

export interface AllowedValue {
    code: string;
    label: string;
    sortOrder: number;
    isActive: boolean;
}

export interface AttributeDefinition {
    id: string;
    code: string;
    label: string;
    dataType: AttributeDataType;
    isRequired: boolean;
    status: ActiveStatus;
    applicableCategoryIds: string[]; // empty = every category
    allowedValues: AllowedValue[];
    version: string;
}

export interface CreateAttributeRequest {
    code: string;
    label: string;
    dataType: AttributeDataType;
    isRequired: boolean;
    applicableCategoryIds: string[];
}

// ---------- Units of measure ----------

export type DimensionType = 'Count' | 'Length' | 'Mass' | 'Area' | 'Volume' | 'Time';

export interface Unit {
    id: string;
    code: string;
    name: string;
    symbol: string | null;
    referenceFactor: number; // how many reference units one of this unit equals
    decimalPrecision: number;
    isReferenceUnit: boolean;
    isStandard: boolean;
    status: ActiveStatus;
}

export interface UomClass {
    id: string;
    classCode: string;
    name: string;
    dimensionType: DimensionType;
    status: ActiveStatus;
    units: Unit[];
    version: string; // also the version of its units
}

export interface CreateUomClassRequest {
    classCode: string;
    name: string;
    dimensionType: DimensionType;
    referenceUnitCode: string;
    referenceUnitName: string;
    referenceUnitSymbol: string | null;
    decimalPrecision: number;
    isStandard: boolean;
}

export interface UnitInput {
    name: string;
    symbol: string | null;
    referenceFactor: number;
    decimalPrecision: number;
}

export interface UomConversion {
    id: string;
    fromUomId: string;
    fromUomCode: string;
    toUomId: string;
    toUomCode: string;
    numerator: number;
    denominator: number;
    effectiveFrom: string;
    effectiveTo: string | null;
    status: 'Active' | 'Retired';
    version: string;
}

export interface CreateConversionRequest {
    fromUomId: string;
    toUomId: string;
    numerator: number;
    denominator: number;
    effectiveFrom: string;
    effectiveTo: string | null;
}

export interface RetireConversionRequest {
    endDate: string;
    replacement: { numerator: number; denominator: number; effectiveTo: string | null } | null;
    version: string;
}

// ---------- Attachments, imports, audit ----------

export type AttachmentOwnerType = 'BusinessPartner' | 'Item';

export interface Attachment {
    id: string;
    fileName: string;
    contentType: string;
    sizeBytes: number;
    description: string | null;
    uploadedAt: string;
    version: string;
}

export type ImportEntityKind = 'BusinessPartner' | 'Item';
export type ImportBatchStatus = 'Uploaded' | 'Validated' | 'Committed' | 'Cancelled' | 'Failed';
export type ImportRowOutcome = 'Created' | 'Updated' | 'Skipped' | 'Failed';

export interface ImportBatchListItem {
    id: string;
    entityKind: ImportEntityKind;
    fileName: string;
    status: ImportBatchStatus;
    totalRows: number;
    failedCount: number;
    createdAt: string;
}

export interface ImportRow {
    rowNumber: number;
    outcome: ImportRowOutcome;
    naturalKey: string | null;
    errorCode: string | null;
    message: string | null;
}

export interface ImportBatch extends ImportBatchListItem {
    createdCount: number; // before the commit: the rows that will be created
    skippedCount: number;
    committedAt: string | null;
    rows: ImportRow[];
}

export interface MasterDataAuditItem {
    id: string;
    occurredAt: string;
    actorId: string | null;
    actorName: string | null;
    action: string;
    subjectType: string;
    subjectId: string | null;
    outcome: string;
    correlationId: string | null;
    detailsJson: string | null;
}
