using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class UomClassConfiguration : IEntityTypeConfiguration<UomClass>
{
    public void Configure(EntityTypeBuilder<UomClass> builder)
    {
        builder.ConfigureAggregateRoot("UomClasses");

        builder.Property(c => c.ClassCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(c => c.ClassCode).IsUnique().HasDatabaseName(UniqueIndexes.UomClassCode);

        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.DimensionType).AsName();
        builder.Property(c => c.Status).AsName();

        // Picked from Units, so it is not a relationship of its own
        builder.Ignore(c => c.ReferenceUnit);

        builder.HasMany(c => c.Units).WithOne().HasForeignKey(u => u.UomClassId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(c => c.Units).HasField("_units").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
