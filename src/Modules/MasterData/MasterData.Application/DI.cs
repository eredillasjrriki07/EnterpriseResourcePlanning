using ERP.Messaging;
using Identity.Contracts.Permissions;
using MasterData.Application.Attachments;
using MasterData.Application.Audit;
using MasterData.Application.BusinessPartners;
using MasterData.Application.BusinessPartners.Addresses;
using MasterData.Application.BusinessPartners.ContactPoints;
using MasterData.Application.BusinessPartners.Identifiers;
using MasterData.Application.BusinessPartners.Relationships;
using MasterData.Application.BusinessPartners.Roles;
using MasterData.Application.Categories;
using MasterData.Application.Categories.Attributes;
using MasterData.Application.Common;
using MasterData.Application.EventHandlers;
using MasterData.Application.Exports;
using MasterData.Application.Imports;
using MasterData.Application.Items;
using MasterData.Application.Items.Attributes;
using MasterData.Application.Items.Identifiers;
using MasterData.Application.Items.SupplierReferences;
using MasterData.Application.Items.Units;
using MasterData.Application.Options;
using MasterData.Application.UnitsOfMeasure.Classes;
using MasterData.Application.UnitsOfMeasure.Conversions;
using MasterData.Application.UnitsOfMeasure.Units;
using MasterData.Contracts.Permissions;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Categories;
using MasterData.Domain.Items;
using MasterData.Domain.Support;
using MasterData.Domain.UoM;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasterData.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddMasterDataApplication(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ---------- Options ----------
        services.Configure<PagingOptions>(configuration.GetSection(PagingOptions.SectionName));
        services.Configure<CodeNumberingOptions>(configuration.GetSection(CodeNumberingOptions.SectionName));
        services.Configure<PartnerIdentifierOptions>(configuration.GetSection(PartnerIdentifierOptions.SectionName));
        services.Configure<AttachmentOptions>(configuration.GetSection(AttachmentOptions.SectionName));
        services.Configure<ImportOptions>(configuration.GetSection(ImportOptions.SectionName));
        services.Configure<ExportOptions>(configuration.GetSection(ExportOptions.SectionName));

        // ---------- Permissions (Identity collects every provider at startup) ----------
        services.AddSingleton<IPermissionProvider, MasterDataPermissionProvider>();

        // ---------- Helpers ----------
        services.AddScoped<AuditTrail>();
        services.AddScoped<CodeGenerator>();
        services.AddScoped<UsageGuard>();
        services.AddScoped<UomCompatibilityLoader>();
        services.AddScoped<BusinessPartnerBuilder>();
        services.AddScoped<DuplicateFinder>();
        services.AddScoped<ItemBuilder>();
        services.AddScoped<ItemAttributeApplier>();
        services.AddScoped<BaseUnitGuard>();
        services.AddScoped<SupplierReferenceRules>();
        services.AddScoped<AttachmentAccess>();
        services.AddScoped<ImporterResolver>();
        services.AddScoped<IRowImporter, BusinessPartnerImporter>();
        services.AddScoped<IRowImporter, ItemImporter>();

        // ---------- Use cases: Business partners ----------
        services.AddScoped<AddAddressHandler>();
        services.AddScoped<AddContactPointHandler>();
        services.AddScoped<AddIdentifierHandler>();
        services.AddScoped<AddPartnerRoleHandler>();
        services.AddScoped<ChangeRelationshipValidityHandler>();
        services.AddScoped<CreateBusinessPartnerHandler>();
        services.AddScoped<CreateRelationshipHandler>();
        services.AddScoped<DeactivateBusinessPartnerHandler>();
        services.AddScoped<DisablePartnerRoleHandler>();
        services.AddScoped<EnablePartnerRoleHandler>();
        services.AddScoped<GetBusinessPartnerHandler>();
        services.AddScoped<ReactivateBusinessPartnerHandler>();
        services.AddScoped<RemoveAddressHandler>();
        services.AddScoped<RemoveContactPointHandler>();
        services.AddScoped<RemoveIdentifierHandler>();
        services.AddScoped<RemoveRelationshipHandler>();
        services.AddScoped<SearchBusinessPartnersHandler>();
        services.AddScoped<UpdateAddressHandler>();
        services.AddScoped<UpdateBusinessPartnerHandler>();
        services.AddScoped<UpdateContactPointHandler>();
        services.AddScoped<UpdateCustomerProfileHandler>();
        services.AddScoped<UpdateIdentifierHandler>();
        services.AddScoped<UpdateSupplierProfileHandler>();

        // ---------- Use cases: Items ----------
        services.AddScoped<AddItemConversionHandler>();
        services.AddScoped<AddItemIdentifierHandler>();
        services.AddScoped<CreateItemHandler>();
        services.AddScoped<CreateSupplierReferenceHandler>();
        services.AddScoped<DeactivateItemHandler>();
        services.AddScoped<GetItemHandler>();
        services.AddScoped<ReactivateItemHandler>();
        services.AddScoped<RemoveItemConversionHandler>();
        services.AddScoped<RemoveItemIdentifierHandler>();
        services.AddScoped<RemoveSupplierReferenceHandler>();
        services.AddScoped<SearchItemsHandler>();
        services.AddScoped<SetItemAttributesHandler>();
        services.AddScoped<SetUnitProfileHandler>();
        services.AddScoped<UpdateItemHandler>();
        services.AddScoped<UpdateSupplierReferenceHandler>();

        // ---------- Use cases: Categories and attributes ----------
        services.AddScoped<CreateAttributeHandler>();
        services.AddScoped<CreateCategoryHandler>();
        services.AddScoped<DeactivateCategoryHandler>();
        services.AddScoped<GetAttributesHandler>();
        services.AddScoped<GetCategoryHandler>();
        services.AddScoped<GetCategoryTreeHandler>();
        services.AddScoped<ManageAllowedValuesHandler>();
        services.AddScoped<MoveCategoryHandler>();
        services.AddScoped<ReactivateCategoryHandler>();
        services.AddScoped<SetAttributeStatusHandler>();
        services.AddScoped<UpdateAttributeHandler>();
        services.AddScoped<UpdateCategoryHandler>();

        // ---------- Use cases: Units of measure ----------
        services.AddScoped<AddUnitHandler>();
        services.AddScoped<CreateConversionHandler>();
        services.AddScoped<CreateUomClassHandler>();
        services.AddScoped<DeactivateUnitHandler>();
        services.AddScoped<DeactivateUomClassHandler>();
        services.AddScoped<GetConversionsHandler>();
        services.AddScoped<GetUomClassesHandler>();
        services.AddScoped<GetUomClassHandler>();
        services.AddScoped<ReactivateUnitHandler>();
        services.AddScoped<ReactivateUomClassHandler>();
        services.AddScoped<RenameUomClassHandler>();
        services.AddScoped<RetireConversionHandler>();
        services.AddScoped<UpdateUnitHandler>();

        // ---------- Use cases: Attachments ----------
        services.AddScoped<DownloadAttachmentHandler>();
        services.AddScoped<GetAttachmentsHandler>();
        services.AddScoped<RemoveAttachmentHandler>();
        services.AddScoped<UpdateAttachmentHandler>();
        services.AddScoped<UploadAttachmentHandler>();

        // ---------- Use cases: Imports ----------
        services.AddScoped<CancelImportHandler>();
        services.AddScoped<CommitImportHandler>();
        services.AddScoped<GetImportHandler>();
        services.AddScoped<PreviewImportHandler>();
        services.AddScoped<SearchImportsHandler>();

        // ---------- Use cases: Exports ----------
        services.AddScoped<ExportHandler>();

        // ---------- Use cases: Audit ----------
        services.AddScoped<SearchAuditHistoryHandler>();

        // ---------- Domain event handlers ----------
        // Audit writer: every event
        services.AddScoped<IDomainEventHandler<BusinessPartnerCreated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerUpdated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerDeactivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerReactivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerRoleAdded>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerRoleRemoved>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<PartyAddressChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<PartyContactChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<PartyIdentifierChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<PartyRelationshipChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<ItemCreated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<ItemUpdated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<ItemDeactivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<ItemReactivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<ItemCategoryChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UnitOfMeasureChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UomConversionChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<MasterDataImportCompleted>, AuditEventHandler>();

        // Integration events for other modules (through the outbox)
        services.AddScoped<IDomainEventHandler<BusinessPartnerCreated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerUpdated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerDeactivated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerReactivated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerRoleAdded>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<BusinessPartnerRoleRemoved>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<PartyAddressChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<PartyContactChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<PartyIdentifierChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<PartyRelationshipChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<ItemCreated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<ItemUpdated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<ItemDeactivated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<ItemReactivated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<ItemCategoryChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<UnitOfMeasureChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<UomConversionChanged>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<MasterDataImportCompleted>, IntegrationEventPublisher>();

        return services;
    }
}
