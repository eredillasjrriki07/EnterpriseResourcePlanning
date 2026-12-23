using MasterData.Domain.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ItemIdentifierConfiguration : IEntityTypeConfiguration<ItemIdentifier>
{
    public void Configure(EntityTypeBuilder<ItemIdentifier> builder)
    {
        builder.ConfigureEntity("ItemIdentifiers");

        builder.Property(i => i.Type).AsName();
        builder.Property(i => i.Value).HasMaxLength(60).IsRequired();
        builder.Property(i => i.Scope).HasMaxLength(100).IsRequired();   // "" when there is none
        builder.Property(i => i.IsPrimary).IsRequired();

        builder.HasIndex(i => new { i.Type, i.Value, i.Scope }).IsUnique().HasDatabaseName(UniqueIndexes.ItemIdentifier);
        builder.HasIndex(i => i.Value);
    }
}
