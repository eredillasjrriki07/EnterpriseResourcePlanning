using MasterData.Domain.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class AttributeDefinitionConfiguration : IEntityTypeConfiguration<AttributeDefinition>
{
    private const string ApplicableCategoryIdsField = "_applicableCategoryIds";

    public void Configure(EntityTypeBuilder<AttributeDefinition> builder)
    {
        builder.ConfigureAggregateRoot("AttributeDefinitions");

        builder.Property(a => a.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(a => a.Code).IsUnique().HasDatabaseName(UniqueIndexes.AttributeCode);

        builder.Property(a => a.Label).HasMaxLength(150).IsRequired();
        builder.Property(a => a.DataType).AsName();
        builder.Property(a => a.IsRequired).IsRequired();
        builder.Property(a => a.Status).AsName();

        // A uuid[] column. Empty means the attribute applies to every category.
        builder.Ignore(a => a.ApplicableCategoryIds);
        builder.PrimitiveCollection<List<Guid>>(ApplicableCategoryIdsField)
            .HasColumnName("ApplicableCategoryIds")
            .IsRequired();

        builder.HasMany(a => a.AllowedValues)
            .WithOne()
            .HasForeignKey(v => v.AttributeDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(a => a.AllowedValues)
            .HasField("_allowedValues")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
