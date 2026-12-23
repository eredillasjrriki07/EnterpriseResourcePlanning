using MasterData.Domain.Categories;
using MasterData.Domain.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ItemAttributeValueConfiguration : IEntityTypeConfiguration<ItemAttributeValue>
{
    public void Configure(EntityTypeBuilder<ItemAttributeValue> builder)
    {
        builder.ConfigureEntity("ItemAttributeValues");

        builder.Property(a => a.AttributeCode).HasMaxLength(50).IsRequired();

        // One column per data type. Only the one that matches the definition is filled.
        builder.ComplexProperty(a => a.Value, value =>
        {
            value.IsRequired();
            value.Property(v => v.Text).HasColumnName("TextValue").HasMaxLength(500);
            value.Property(v => v.Number).HasColumnName("NumberValue");
            value.Property(v => v.Boolean).HasColumnName("BooleanValue");
            value.Property(v => v.Date).HasColumnName("DateValue");
            value.Property(v => v.LookupCode).HasColumnName("LookupCode").HasMaxLength(50);
        });

        builder.HasIndex(a => new { a.ItemId, a.AttributeDefinitionId }).IsUnique();

        builder.HasOne<AttributeDefinition>().WithMany().HasForeignKey(a => a.AttributeDefinitionId).OnDelete(DeleteBehavior.Restrict);
    }
}
