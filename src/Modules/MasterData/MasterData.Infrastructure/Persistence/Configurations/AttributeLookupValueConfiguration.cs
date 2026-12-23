using MasterData.Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class AttributeLookupValueConfiguration : IEntityTypeConfiguration<AttributeLookupValue>
{
    public void Configure(EntityTypeBuilder<AttributeLookupValue> builder)
    {
        builder.ConfigureEntity("AttributeLookupValues");

        builder.Property(v => v.Code).HasMaxLength(50).IsRequired();
        builder.Property(v => v.Label).HasMaxLength(150).IsRequired();
        builder.Property(v => v.SortOrder).IsRequired();
        builder.Property(v => v.IsActive).IsRequired();

        builder.HasIndex(v => new { v.AttributeDefinitionId, v.Code }).IsUnique();
    }
}
