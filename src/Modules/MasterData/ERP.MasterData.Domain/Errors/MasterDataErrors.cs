using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Errors;

/// <summary>Domain error catalogue. Codes are prefixed "masterdata." (the permission module key is "master-data").</summary>
public static class MasterDataErrors
{
    private static DomainException V(string code, string msg) => new($"masterdata.{code}", msg, DomainErrorKind.Validation);
    private static DomainException C(string code, string msg) => new($"masterdata.{code}", msg, DomainErrorKind.Conflict);
    private static DomainException N(string code, string msg) => new($"masterdata.{code}", msg, DomainErrorKind.NotFound);

    // ---- generic validation
    public static DomainException Required(string field) => V("required", $"{field} is required.");
    public static DomainException TooLong(string field, int max) => V("too_long", $"{field} must be at most {max} characters.");
    public static DomainException InvalidCode(string field) => V("invalid_code", $"{field} is not a valid code.");
    public static DomainException InvalidDateRange() => V("invalid_date_range", "The end date cannot be before the start date.");
    public static DomainException InvalidCountryCode() => V("invalid_country_code", "Country must be a two-letter ISO code.");
    public static DomainException InvalidEmail() => V("invalid_email", "The email address is not valid.");
    public static DomainException InvalidPhone() => V("invalid_phone", "The phone number is not valid.");
    public static DomainException InvalidWebsite() => V("invalid_website", "The website must be an http or https URL.");

    // ---- business partner
    public static DomainException PartnerInactive() => C("partner_inactive", "The business partner is inactive.");
    public static DomainException PartnerAlreadyInactive() => C("partner_already_inactive", "The business partner is already inactive.");
    public static DomainException PartnerAlreadyActive() => C("partner_already_active", "The business partner is already active.");
    public static DomainException PartnerCodeImmutable() => C("partner_code_immutable", "The partner code cannot change after it has been referenced by a transaction.");
    public static DomainException RoleAlreadyEnabled() => C("role_already_enabled", "The role is already enabled for this partner.");
    public static DomainException RoleNotFound() => N("role_not_found", "The partner does not have this role.");
    public static DomainException RoleNotEnabled() => C("role_not_enabled", "The role is not enabled.");
    public static DomainException RoleRequired(string role) => C("role_required", $"The partner must have the {role} role enabled.");
    public static DomainException AddressNotFound() => N("address_not_found", "The address was not found.");
    public static DomainException AddressInUse() => C("address_in_use", "The address is a default on a customer or supplier profile.");
    public static DomainException ContactPointNotFound() => N("contact_point_not_found", "The contact point was not found.");
    public static DomainException IdentifierNotFound() => N("identifier_not_found", "The identifier was not found.");
    public static DomainException IdentifierDuplicate() => C("identifier_duplicate", "The partner already has this identifier.");

    // ---- relationships
    public static DomainException RelationshipSelfReference() => V("relationship_self_reference", "A partner cannot relate to itself.");
    public static DomainException RelationshipCycle() => C("relationship_cycle", "This relationship would create a cycle in the hierarchy.");
    public static DomainException RelationshipContactMustBePerson() => V("relationship_contact_must_be_person", "A contact must be a Person partner.");
    public static DomainException RelationshipParentMustBeOrganization() => V("relationship_parent_must_be_organization", "Parent relationships apply to Organization partners only.");

    // ---- items
    public static DomainException ItemInactive() => C("item_inactive", "The item is inactive.");
    public static DomainException ItemAlreadyInactive() => C("item_already_inactive", "The item is already inactive.");
    public static DomainException ItemAlreadyActive() => C("item_already_active", "The item is already active.");
    public static DomainException ItemCodeImmutable() => C("item_code_immutable", "The item code cannot change after it has been used in a transaction.");
    public static DomainException BaseUomRequired() => V("base_uom_required", "A stocked item requires a base unit of measure.");
    public static DomainException UomCannotConvert(Guid uomId) => V("uom_cannot_convert", $"Unit {uomId} cannot be converted to the item's base unit.");
    public static DomainException ItemIdentifierInvalid(string reason) => V("item_identifier_invalid", reason);
    public static DomainException ItemIdentifierDuplicate() => C("item_identifier_duplicate", "The item already has this identifier.");
    public static DomainException ItemIdentifierNotFound() => N("item_identifier_not_found", "The item identifier was not found.");
    public static DomainException ItemUomConversionDuplicate() => C("item_uom_conversion_duplicate", "The item already has a conversion between these units.");
    public static DomainException ItemUomConversionNotFound() => N("item_uom_conversion_not_found", "The item conversion was not found.");
    public static DomainException ItemUomConversionInUse() => C("item_uom_conversion_in_use", "The conversion is used by the item's unit profile.");
    public static DomainException InvalidLeadTime() => V("invalid_lead_time", "Lead time must be zero or more days.");

    // ---- attributes
    public static DomainException AttributeNotApplicable(string code) => V("attribute_not_applicable", $"Attribute {code} does not apply to this item's category.");
    public static DomainException AttributeValueInvalid(string code, string reason) => V("attribute_value_invalid", $"Attribute {code}: {reason}");
    public static DomainException AttributeRequiredMissing(string code) => V("attribute_required_missing", $"Attribute {code} is required.");
    public static DomainException AttributeInactive() => C("attribute_inactive", "The attribute definition is inactive.");
    public static DomainException AttributeLookupValueDuplicate() => C("attribute_lookup_value_duplicate", "The lookup value already exists.");
    public static DomainException AttributeLookupValueNotFound() => N("attribute_lookup_value_not_found", "The lookup value was not found.");
    public static DomainException AttributeNotLookup() => V("attribute_not_lookup", "Only lookup attributes have allowed values.");

    // ---- units of measure
    public static DomainException UnitDuplicate() => C("unit_duplicate", "A unit with this code already exists in the class.");
    public static DomainException UnitNotFound() => N("unit_not_found", "The unit of measure was not found.");
    public static DomainException UnitInactive() => C("unit_inactive", "The unit of measure is inactive.");
    public static DomainException ReferenceUnitProtected() => C("reference_unit_protected", "The reference unit cannot be deactivated while other units are active.");
    public static DomainException InvalidPrecision() => V("invalid_precision", "Decimal precision must be between 0 and 6.");
    public static DomainException InvalidFactor() => V("invalid_factor", "The factor must be greater than zero.");
    public static DomainException UomClassInactive() => C("uom_class_inactive", "The unit class is inactive.");
    public static DomainException UomIncompatibleDimensions() => V("uom_incompatible_dimensions", "Units must share the same dimension.");
    public static DomainException UomConversionSameUnit() => V("uom_conversion_same_unit", "A conversion needs two different units.");
    public static DomainException UomConversionOverlap() => C("uom_conversion_overlap", "An active conversion already covers part of this date range.");
    public static DomainException UomConversionInconsistent() => C("uom_conversion_inconsistent", "The reverse conversion is not the reciprocal of this one.");
    public static DomainException UomConversionAlreadyRetired() => C("uom_conversion_already_retired", "The conversion is already retired.");

    // ---- categories
    public static DomainException CategoryInactive() => C("category_inactive", "The category is inactive.");
    public static DomainException CategoryAlreadyInactive() => C("category_already_inactive", "The category is already inactive.");
    public static DomainException CategoryAlreadyActive() => C("category_already_active", "The category is already active.");
    public static DomainException CategoryCycle() => C("category_cycle", "A category cannot be moved under itself or its own descendants.");
    public static DomainException CategoryHasActiveChildren() => C("category_has_active_children", "The category has active child categories.");
    public static DomainException CategoryHasActiveItems() => C("category_has_active_items", "The category has active items.");

    // ---- attachments and imports
    public static DomainException InvalidAttachmentSize(long max) => V("invalid_attachment_size", $"The file must be between 1 byte and {max} bytes.");
    public static DomainException ImportInvalidState(string from, string to) => C("import_invalid_state", $"An import batch in state {from} cannot move to {to}.");
}