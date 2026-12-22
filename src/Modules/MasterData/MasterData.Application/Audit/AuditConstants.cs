namespace MasterData.Application.Audit;

public static class AuditOutcome
{
    public const string Success = "Success";
    public const string Failure = "Failure";
    public const string Denied = "Denied";
}

public static class AuditSubjects
{
    public const string BusinessPartner = "BusinessPartner";
    public const string Relationship = "PartyRelationship";
    public const string Item = "Item";
    public const string SupplierItemReference = "SupplierItemReference";
    public const string ItemCategory = "ItemCategory";
    public const string AttributeDefinition = "AttributeDefinition";
    public const string UomClass = "UomClass";
    public const string UnitOfMeasure = "UnitOfMeasure";
    public const string UomConversion = "UomConversion";
    public const string Attachment = "Attachment";
    public const string ImportBatch = "ImportBatch";
    public const string Export = "Export";
}
