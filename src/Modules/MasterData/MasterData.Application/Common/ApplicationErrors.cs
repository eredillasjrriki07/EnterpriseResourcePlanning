using ERP.SharedKernel.Primitives;

namespace MasterData.Application.Common;

// Errors that need the database or another module. The aggregates' own rules are in MasterDataErrors.
public static class ApplicationErrors
{
    private static DomainException Conflict(string code, string message) => new($"masterdata.{code}", message, DomainErrorKind.Conflict);
    private static DomainException NotFound(string code, string message) => new($"masterdata.{code}", message, DomainErrorKind.NotFound);

    // ---------- Not found ----------
    public static DomainException PartnerNotFound() => NotFound("partner_not_found", "The business partner was not found.");
    public static DomainException RelationshipNotFound() => NotFound("relationship_not_found", "The relationship was not found.");
    public static DomainException ItemNotFound() => NotFound("item_not_found", "The item was not found.");
    public static DomainException SupplierReferenceNotFound() => NotFound("supplier_reference_not_found", "The supplier item reference was not found.");
    public static DomainException CategoryNotFound() => NotFound("category_not_found", "The category was not found.");
    public static DomainException AttributeNotFound() => NotFound("attribute_not_found", "The attribute definition was not found.");
    public static DomainException UomClassNotFound() => NotFound("uom_class_not_found", "The unit class was not found.");
    public static DomainException UomConversionNotFound() => NotFound("uom_conversion_not_found", "The conversion was not found.");
    public static DomainException AttachmentNotFound() => NotFound("attachment_not_found", "The attachment was not found.");
    public static DomainException ImportBatchNotFound() => NotFound("import_batch_not_found", "The import batch was not found.");

    // ---------- Already taken ----------
    public static DomainException PartnerCodeTaken() => Conflict("partner_code_taken", "Another business partner already uses this code.");
    public static DomainException PartnerIdentifierTaken() => Conflict("partner_identifier_taken", "Another business partner already has this identifier.");
    public static DomainException RoleAlreadyExists() => Conflict("role_already_exists", "The partner already has this role. Re-enable it instead.");
    public static DomainException RelationshipExists() => Conflict("relationship_exists", "This relationship already exists.");
    public static DomainException ItemCodeTaken() => Conflict("item_code_taken", "Another item already uses this code.");
    public static DomainException ItemIdentifierTaken() => Conflict("item_identifier_taken", "Another item already has this identifier.");
    public static DomainException SupplierReferenceExists() => Conflict("supplier_reference_exists", "This supplier already has a reference for this item.");
    public static DomainException SupplierItemCodeTaken() => Conflict("supplier_item_code_taken", "This supplier already uses this code for another item.");
    public static DomainException CategoryCodeTaken() => Conflict("category_code_taken", "Another category already uses this code.");
    public static DomainException AttributeCodeTaken() => Conflict("attribute_code_taken", "Another attribute already uses this code.");
    public static DomainException UomClassCodeTaken() => Conflict("uom_class_code_taken", "Another unit class already uses this code.");
    public static DomainException UomCodeTaken() => Conflict("uom_code_taken", "Another unit already uses this code.");

    // ---------- State ----------
    public static DomainException ConcurrencyConflict() => Conflict("concurrency_conflict", "The record was changed by someone else. Reload it and try again.");
    public static DomainException InUse() => Conflict("in_use", "The record is used by open documents.");
    public static DomainException UnitUsedByItems() => Conflict("unit_used_by_items", "Active items still use this unit.");
    public static DomainException ConversionUsedByItems() => Conflict("conversion_used_by_items", "Active items still depend on this conversion. Retire it with a replacement.");
    public static DomainException UnitFactorLocked() => Conflict("unit_factor_locked", "The factor cannot change because the unit is already in use.");
    public static DomainException BaseUnitLocked() => Conflict("base_unit_locked", "The base unit cannot change because the item is already in use.");
    public static DomainException IdempotencyKeyReused() => Conflict("idempotency_key_reused", "This idempotency key was already used for a different file.");

    // ---------- Permission that depends on the content of the request ----------
    public static DomainException Forbidden() => new("masterdata.forbidden", "You are not allowed to do this.", DomainErrorKind.Forbidden);
}
