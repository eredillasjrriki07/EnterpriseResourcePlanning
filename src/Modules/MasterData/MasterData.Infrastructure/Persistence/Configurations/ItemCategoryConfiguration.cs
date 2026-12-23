using MasterData.Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ItemCategoryConfiguration : IEntityTypeConfiguration<ItemCategory>
{
    public void Configure(EntityTypeBuilder<ItemCategory> builder)
    {
        builder.ConfigureAggregateRoot("ItemCategories");

        builder.OwnsOne(c => c.CategoryCode, code =>
        {
            code.Property(c => c.Value).HasColumnName("CategoryCode").HasMaxLength(20).IsRequired();
            code.HasIndex(c => c.Value).IsUnique().HasDatabaseName(UniqueIndexes.CategoryCode);
        });
        builder.Navigation(c => c.CategoryCode).IsRequired();

        builder.Property(c => c.Name).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(1000);
        builder.Property(c => c.SortOrder).IsRequired();
        builder.Property(c => c.Status).AsName();

        builder.HasOne<ItemCategory>().WithMany().HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
