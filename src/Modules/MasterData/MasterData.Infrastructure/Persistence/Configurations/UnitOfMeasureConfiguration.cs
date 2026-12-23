using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class UnitOfMeasureConfiguration : IEntityTypeConfiguration<UnitOfMeasure>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
    {
        builder.ConfigureEntity("UnitsOfMeasure");

        // Unique across all classes, not only inside one
        builder.OwnsOne(u => u.Code, code =>
        {
            code.Property(c => c.Value).HasColumnName("Code").HasMaxLength(10).IsRequired();
            code.HasIndex(c => c.Value).IsUnique().HasDatabaseName(UniqueIndexes.UomCode);
        });
        builder.Navigation(u => u.Code).IsRequired();

        builder.Property(u => u.DimensionType).AsName();
        builder.Property(u => u.Name).HasMaxLength(100).IsRequired();
        builder.Property(u => u.Symbol).HasMaxLength(10);
        builder.Property(u => u.ReferenceFactor).HasColumnType("numeric").IsRequired();   // exact, never rounded
        builder.Property(u => u.DecimalPrecision).IsRequired();
        builder.Property(u => u.IsReferenceUnit).IsRequired();
        builder.Property(u => u.IsStandard).IsRequired();
        builder.Property(u => u.Status).AsName();
    }
}
