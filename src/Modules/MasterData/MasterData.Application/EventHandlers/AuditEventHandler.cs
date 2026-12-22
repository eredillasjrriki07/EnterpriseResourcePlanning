using ERP.Messaging;
using MasterData.Application.Audit;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Categories;
using MasterData.Domain.Items;
using MasterData.Domain.Support;
using MasterData.Domain.UoM;

namespace MasterData.Application.EventHandlers;

// Enums are written by name. Identifier and contact values are never written, only their ids.
public sealed class AuditEventHandler(AuditTrail audit) :
    IDomainEventHandler<BusinessPartnerCreated>,
    IDomainEventHandler<BusinessPartnerUpdated>,
    IDomainEventHandler<BusinessPartnerDeactivated>,
    IDomainEventHandler<BusinessPartnerReactivated>,
    IDomainEventHandler<BusinessPartnerRoleAdded>,
    IDomainEventHandler<BusinessPartnerRoleRemoved>,
    IDomainEventHandler<PartyAddressChanged>,
    IDomainEventHandler<PartyContactChanged>,
    IDomainEventHandler<PartyIdentifierChanged>,
    IDomainEventHandler<PartyRelationshipChanged>,
    IDomainEventHandler<ItemCreated>,
    IDomainEventHandler<ItemUpdated>,
    IDomainEventHandler<ItemDeactivated>,
    IDomainEventHandler<ItemReactivated>,
    IDomainEventHandler<ItemCategoryChanged>,
    IDomainEventHandler<UnitOfMeasureChanged>,
    IDomainEventHandler<UomConversionChanged>,
    IDomainEventHandler<MasterDataImportCompleted>
{
    // ---------- Business partners ----------

    public Task HandleAsync(BusinessPartnerCreated e, CancellationToken ct) =>
        Write("BusinessPartnerCreated", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e,
            new { e.PartnerCode, partyType = e.PartyType.ToString() });

    public Task HandleAsync(BusinessPartnerUpdated e, CancellationToken ct) =>
        Write("BusinessPartnerUpdated", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e, new { e.ChangedProperties });

    public Task HandleAsync(BusinessPartnerDeactivated e, CancellationToken ct) =>
        Write("BusinessPartnerDeactivated", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e);

    public Task HandleAsync(BusinessPartnerReactivated e, CancellationToken ct) =>
        Write("BusinessPartnerReactivated", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e);

    public Task HandleAsync(BusinessPartnerRoleAdded e, CancellationToken ct) =>
        Write("BusinessPartnerRoleAdded", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e, new { role = e.RoleType.ToString() });

    public Task HandleAsync(BusinessPartnerRoleRemoved e, CancellationToken ct) =>
        Write("BusinessPartnerRoleRemoved", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e, new { role = e.RoleType.ToString() });

    public Task HandleAsync(PartyAddressChanged e, CancellationToken ct) =>
        Write("PartyAddressChanged", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e, new { e.AddressId, change = e.Change.ToString() });

    public Task HandleAsync(PartyContactChanged e, CancellationToken ct) =>
        Write("PartyContactChanged", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e, new { e.ContactPointId, change = e.Change.ToString() });

    public Task HandleAsync(PartyIdentifierChanged e, CancellationToken ct) =>
        Write("PartyIdentifierChanged", AuditSubjects.BusinessPartner, e.BusinessPartnerId, e, new { e.IdentifierId, change = e.Change.ToString() });

    public Task HandleAsync(PartyRelationshipChanged e, CancellationToken ct) =>
        Write("PartyRelationshipChanged", AuditSubjects.Relationship, e.RelationshipId, e,
            new { e.FromPartyId, e.ToPartyId, type = e.RelationshipType.ToString(), change = e.Change.ToString() });

    // ---------- Items ----------

    public Task HandleAsync(ItemCreated e, CancellationToken ct) =>
        Write("ItemCreated", AuditSubjects.Item, e.ItemId, e, new { e.ItemCode, itemType = e.ItemType.ToString() });

    public Task HandleAsync(ItemUpdated e, CancellationToken ct) =>
        Write("ItemUpdated", AuditSubjects.Item, e.ItemId, e, new { e.ChangedProperties });

    public Task HandleAsync(ItemDeactivated e, CancellationToken ct) =>
        Write("ItemDeactivated", AuditSubjects.Item, e.ItemId, e);

    public Task HandleAsync(ItemReactivated e, CancellationToken ct) =>
        Write("ItemReactivated", AuditSubjects.Item, e.ItemId, e);

    // ---------- Reference data ----------

    public Task HandleAsync(ItemCategoryChanged e, CancellationToken ct) =>
        Write("ItemCategoryChanged", AuditSubjects.ItemCategory, e.CategoryId, e,
            new { e.CategoryCode, change = e.Change.ToString(), e.ChangedProperties });

    public Task HandleAsync(UnitOfMeasureChanged e, CancellationToken ct) =>
        Write("UnitOfMeasureChanged", AuditSubjects.UnitOfMeasure, e.UnitId, e,
            new { e.UomClassId, e.UnitCode, change = e.Change.ToString() });

    public Task HandleAsync(UomConversionChanged e, CancellationToken ct) =>
        Write("UomConversionChanged", AuditSubjects.UomConversion, e.ConversionId, e,
            new { e.FromUomId, e.ToUomId, change = e.Change.ToString() });

    // ---------- Imports ----------

    public Task HandleAsync(MasterDataImportCompleted e, CancellationToken ct) =>
        Write("MasterDataImportCompleted", AuditSubjects.ImportBatch, e.BatchId, e,
            new { entityKind = e.EntityKind.ToString(), e.CreatedCount, e.UpdatedCount, e.SkippedCount, e.FailedCount });

    // ---------- Helper ----------

    private Task Write(
        string action, string subjectType, Guid subjectId, ERP.SharedKernel.Primitives.IDomainEvent source, object? details = null)
    {
        audit.Record(action, subjectType, subjectId, details, source);
        return Task.CompletedTask;
    }
}
