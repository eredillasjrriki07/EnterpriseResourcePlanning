using MasterData.Domain.Categories;
using MasterData.Domain.Items;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ConfigureAggregateRoot("Items");

        builder.OwnsOne(i => i.ItemCode, code =>
        {
            code.Property(c => c.Value).HasColumnName("ItemCode").HasMaxLength(40).IsRequired();
            code.HasIndex(c => c.Value).IsUnique().HasDatabaseName(UniqueIndexes.ItemCode);
        });
        builder.Navigation(i => i.ItemCode).IsRequired();

        builder.Property(i => i.Name).HasMaxLength(250).IsRequired();
        builder.Property(i => i.Description).HasMaxLength(2000);
        builder.Property(i => i.ItemType).AsName();
        builder.Property(i => i.Status).AsName();
        builder.Property(i => i.IsSellable).IsRequired();
        builder.Property(i => i.IsPurchasable).IsRequired();
        builder.Property(i => i.IsStockTracked).IsRequired();

        builder.HasIndex(i => i.Name);
        builder.HasIndex(i => i.UpdatedAt);

        builder.HasOne<ItemCategory>().WithMany().HasForeignKey(i => i.PrimaryCategoryId).OnDelete(DeleteBehavior.Restrict);

        // The unit profile is optional (services). All its columns are empty when there is none.
        builder.OwnsOne(i => i.UnitProfile, units =>
        {
            units.Property(u => u.BaseUomId).HasColumnName("BaseUomId").IsRequired();
            units.Property(u => u.SalesUomId).HasColumnName("SalesUomId");
            units.Property(u => u.PurchaseUomId).HasColumnName("PurchaseUomId");

            // A uuid[] column, with an index that can answer "which items use this unit?"
            units.PrimitiveCollection(u => u.AllowedUomIds).HasColumnName("AllowedUomIds");
            units.HasIndex(u => u.AllowedUomIds).HasMethod("gin");

            units.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(u => u.BaseUomId).OnDelete(DeleteBehavior.Restrict);
            units.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(u => u.SalesUomId).OnDelete(DeleteBehavior.Restrict);
            units.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(u => u.PurchaseUomId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.HasMany(i => i.Identifiers).WithOne().HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(i => i.AttributeValues).WithOne().HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(i => i.UomConversions).WithOne().HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(i => i.Identifiers).HasField("_identifiers").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.AttributeValues).HasField("_attributeValues").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.UomConversions).HasField("_uomConversions").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
