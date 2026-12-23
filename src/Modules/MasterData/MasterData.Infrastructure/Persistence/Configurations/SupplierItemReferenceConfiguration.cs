using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Items;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class SupplierItemReferenceConfiguration : IEntityTypeConfiguration<SupplierItemReference>
{
    public void Configure(EntityTypeBuilder<SupplierItemReference> builder)
    {
        builder.ConfigureAggregateRoot("SupplierItemReferences");

        builder.Property(r => r.SupplierItemCode).HasMaxLength(60).IsRequired();
        builder.Property(r => r.SupplierDescription).HasMaxLength(250);
        builder.Property(r => r.IsPreferred).IsRequired();
        builder.Property(r => r.LeadTimeDays);

        builder.HasIndex(r => new { r.SupplierPartnerId, r.ItemId }).IsUnique().HasDatabaseName(UniqueIndexes.SupplierReference);
        builder.HasIndex(r => new { r.SupplierPartnerId, r.SupplierItemCode }).IsUnique().HasDatabaseName(UniqueIndexes.SupplierItemCode);

        builder.HasOne<BusinessPartner>().WithMany().HasForeignKey(r => r.SupplierPartnerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Item>().WithMany().HasForeignKey(r => r.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(r => r.DefaultPurchaseUomId).OnDelete(DeleteBehavior.Restrict);
    }
}
