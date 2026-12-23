namespace MasterData.Infrastructure.Persistence;

public static class UniqueIndexes
{
    public const string PartnerCode = "UX_BusinessPartners_PartnerCode";
    public const string PartnerRole = "UX_PartnerRoles_Partner_RoleType";
    public const string PartnerIdentifier = "UX_PartyIdentifiers_Partner_Type_Country_Value";
    public const string Relationship = "UX_PartyRelationships_From_To_Type";
    public const string ItemCode = "UX_Items_ItemCode";
    public const string ItemIdentifier = "UX_ItemIdentifiers_Type_Value_Scope";
    public const string SupplierReference = "UX_SupplierItemReferences_Supplier_Item";
    public const string SupplierItemCode = "UX_SupplierItemReferences_Supplier_Code";
    public const string CategoryCode = "UX_ItemCategories_CategoryCode";
    public const string AttributeCode = "UX_AttributeDefinitions_Code";
    public const string UomClassCode = "UX_UomClasses_ClassCode";
    public const string UomCode = "UX_UnitsOfMeasure_Code";
    public const string ImportIdempotencyKey = "UX_ImportBatches_CreatedBy_IdempotencyKey";
}
