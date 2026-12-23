using ERP.Messaging.Outbox;
using MasterData.Application.Audit;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Categories;
using MasterData.Domain.Items;
using MasterData.Domain.Support;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence;

public sealed class MasterDataDbContext(DbContextOptions<MasterDataDbContext> options) : DbContext(options)
{
    // The same database as Identity, but a schema of its own. Other modules never read these tables.
    public const string SchemaName = "master_data";

    // One database for the whole ERP, so every module reads the same connection string
    public const string ConnectionStringName = "IdentityDb";

    public DbSet<BusinessPartner> BusinessPartners => Set<BusinessPartner>();
    public DbSet<PartyRelationship> PartyRelationships => Set<PartyRelationship>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<SupplierItemReference> SupplierItemReferences => Set<SupplierItemReference>();
    public DbSet<ItemCategory> ItemCategories => Set<ItemCategory>();
    public DbSet<AttributeDefinition> AttributeDefinitions => Set<AttributeDefinition>();
    public DbSet<UomClass> UomClasses => Set<UomClass>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<UomConversion> UomConversions => Set<UomConversion>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);

        // The numbers behind BP-000001, ITM-000001 and CAT-0001
        modelBuilder.HasSequence<long>(CodeSequence.BusinessPartnerSequence);
        modelBuilder.HasSequence<long>(CodeSequence.ItemSequence);
        modelBuilder.HasSequence<long>(CodeSequence.ItemCategorySequence);

        // Picks up every IEntityTypeConfiguration class in this project
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MasterDataDbContext).Assembly);
    }
}
