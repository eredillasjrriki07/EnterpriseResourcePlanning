using ERP.Messaging;
using ERP.SharedKernel.Integration;
using Identity.Contracts;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Contracts.Directories;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Categories;
using MasterData.Domain.Common;
using MasterData.Domain.Items;
using MasterData.Domain.Support;
using MasterData.Domain.UoM;
using Integration = MasterData.Contracts.IntegrationEvents;

namespace MasterData.Application.EventHandlers;

// Domain event -> the public version of it, in the outbox. Codes, names and values stay inside.
public sealed class IntegrationEventPublisher(IMasterDataOutbox outbox, ICurrentActor actor) :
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
    private Guid? ActorId => actor.IdOrNull();

    // ---------- Business partners ----------

    public Task HandleAsync(BusinessPartnerCreated e, CancellationToken ct) =>
        Publish(new Integration.BusinessPartnerCreated(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId));

    public Task HandleAsync(BusinessPartnerUpdated e, CancellationToken ct) =>
        Publish(new Integration.BusinessPartnerUpdated(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId, e.ChangedProperties));

    public Task HandleAsync(BusinessPartnerDeactivated e, CancellationToken ct) =>
        Publish(new Integration.BusinessPartnerDeactivated(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId));

    public Task HandleAsync(BusinessPartnerReactivated e, CancellationToken ct) =>
        Publish(new Integration.BusinessPartnerReactivated(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId));

    public Task HandleAsync(BusinessPartnerRoleAdded e, CancellationToken ct) =>
        Publish(new Integration.BusinessPartnerRoleAdded(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId, Map(e.RoleType)));

    public Task HandleAsync(BusinessPartnerRoleRemoved e, CancellationToken ct) =>
        Publish(new Integration.BusinessPartnerRoleRemoved(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId, Map(e.RoleType)));

    public Task HandleAsync(PartyAddressChanged e, CancellationToken ct) =>
        Publish(new Integration.PartyAddressChanged(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId, e.AddressId, Map(e.Change)));

    public Task HandleAsync(PartyContactChanged e, CancellationToken ct) =>
        Publish(new Integration.PartyContactChanged(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId, e.ContactPointId, Map(e.Change)));

    public Task HandleAsync(PartyIdentifierChanged e, CancellationToken ct) =>
        Publish(new Integration.PartyIdentifierChanged(e.EventId, e.OccurredAt, ActorId, e.BusinessPartnerId, e.IdentifierId, Map(e.Change)));

    public Task HandleAsync(PartyRelationshipChanged e, CancellationToken ct) =>
        Publish(new Integration.PartyRelationshipChanged(e.EventId, e.OccurredAt, ActorId, e.RelationshipId, e.FromPartyId, e.ToPartyId, Map(e.Change)));

    // ---------- Items ----------

    public Task HandleAsync(ItemCreated e, CancellationToken ct) =>
        Publish(new Integration.ItemCreated(e.EventId, e.OccurredAt, ActorId, e.ItemId));

    public Task HandleAsync(ItemUpdated e, CancellationToken ct) =>
        Publish(new Integration.ItemUpdated(e.EventId, e.OccurredAt, ActorId, e.ItemId, e.ChangedProperties));

    public Task HandleAsync(ItemDeactivated e, CancellationToken ct) =>
        Publish(new Integration.ItemDeactivated(e.EventId, e.OccurredAt, ActorId, e.ItemId));

    public Task HandleAsync(ItemReactivated e, CancellationToken ct) =>
        Publish(new Integration.ItemReactivated(e.EventId, e.OccurredAt, ActorId, e.ItemId));

    // ---------- Reference data ----------

    public Task HandleAsync(ItemCategoryChanged e, CancellationToken ct) =>
        Publish(new Integration.ItemCategoryChanged(e.EventId, e.OccurredAt, ActorId, e.CategoryId, Map(e.Change), e.ChangedProperties));

    public Task HandleAsync(UnitOfMeasureChanged e, CancellationToken ct) =>
        Publish(new Integration.UnitOfMeasureChanged(e.EventId, e.OccurredAt, ActorId, e.UomClassId, e.UnitId, Map(e.Change)));

    public Task HandleAsync(UomConversionChanged e, CancellationToken ct) =>
        Publish(new Integration.UomConversionChanged(e.EventId, e.OccurredAt, ActorId, e.ConversionId, e.FromUomId, e.ToUomId, Map(e.Change)));

    // ---------- Imports ----------

    public Task HandleAsync(MasterDataImportCompleted e, CancellationToken ct) =>
        Publish(new Integration.MasterDataImportCompleted(
            e.EventId, e.OccurredAt, ActorId, e.BatchId,
            e.EntityKind == ImportEntityKind.Item ? Integration.ImportedRecordType.Item : Integration.ImportedRecordType.BusinessPartner,
            e.CreatedCount, e.UpdatedCount, e.SkippedCount, e.FailedCount));

    // ---------- Helpers ----------

    private Task Publish(IIntegrationEvent integrationEvent)
    {
        outbox.Add(integrationEvent);
        return Task.CompletedTask;
    }

    private static PartnerRoleKind Map(RoleType role) =>
        role == RoleType.Customer ? PartnerRoleKind.Customer : PartnerRoleKind.Supplier;

    private static Integration.RecordChange Map(ChangeKind change) => change switch
    {
        ChangeKind.Created => Integration.RecordChange.Created,
        ChangeKind.Updated => Integration.RecordChange.Updated,
        _ => Integration.RecordChange.Deleted
    };
}
