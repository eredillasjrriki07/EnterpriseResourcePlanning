using MasterData.Domain.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ImportBatchConfiguration : IEntityTypeConfiguration<ImportBatch>
{
    public void Configure(EntityTypeBuilder<ImportBatch> builder)
    {
        builder.ConfigureAggregateRoot("ImportBatches");

        builder.Property(b => b.EntityKind).AsName();
        builder.Property(b => b.FileName).HasMaxLength(255).IsRequired();
        builder.Property(b => b.Checksum).HasMaxLength(128).IsRequired();
        builder.Property(b => b.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.Property(b => b.TotalRows).IsRequired();
        builder.Property(b => b.Status).AsName();
        builder.Property(b => b.CommittedAt);
        builder.Property(b => b.FailureReason).HasMaxLength(500);

        // Each caller has their own keys
        builder.HasIndex(b => new { b.CreatedBy, b.IdempotencyKey })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName(UniqueIndexes.ImportIdempotencyKey);
        builder.HasIndex(b => b.CreatedAt);

        builder.HasMany(b => b.Rows).WithOne().HasForeignKey(r => r.BatchId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(b => b.Rows).HasField("_rows").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
