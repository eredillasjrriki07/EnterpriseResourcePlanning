using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

// The parts that every table has in common
internal static class ConfigurationExtensions
{
    public static void ConfigureAggregateRoot<T>(this EntityTypeBuilder<T> builder, string table)
        where T : MasterDataAggregateRoot
    {
        builder.ConfigureEntity(table);

        builder.Property(a => a.CreatedAt).IsRequired();
        builder.Property(a => a.CreatedBy);
        builder.Property(a => a.UpdatedAt).IsRequired();
        builder.Property(a => a.UpdatedBy);

        // Optimistic concurrency: PostgreSQL's built-in row version (see SetExpectedVersion)
        builder.Property<uint>("xmin")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.Ignore(a => a.DomainEvents);
    }

    public static void ConfigureEntity<T>(this EntityTypeBuilder<T> builder, string table) where T : Entity<Guid>
    {
        builder.ToTable(table);

        // Ids are made in the Domain. Without this, EF Core would treat a new child as an existing row.
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
    }

    // Stored by name, so the tables stay readable and reordering an enum changes nothing
    public static PropertyBuilder<TEnum> AsName<TEnum>(this PropertyBuilder<TEnum> property) where TEnum : struct, Enum =>
        property.HasConversion<string>().HasMaxLength(30).IsRequired();
}
