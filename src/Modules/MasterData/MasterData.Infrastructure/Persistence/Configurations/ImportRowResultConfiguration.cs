using MasterData.Domain.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ImportRowResultConfiguration : IEntityTypeConfiguration<ImportRowResult>
{
    public void Configure(EntityTypeBuilder<ImportRowResult> builder)
    {
        builder.ConfigureEntity("ImportRowResults");

        builder.Property(r => r.RowNumber).IsRequired();
        builder.Property(r => r.Outcome).AsName();
        builder.Property(r => r.NaturalKey);   // text: copied from the file, so its length is not known
        builder.Property(r => r.ErrorCode).HasMaxLength(100);
        builder.Property(r => r.Message).HasMaxLength(500);

        builder.HasIndex(r => new { r.BatchId, r.RowNumber });
    }
}
