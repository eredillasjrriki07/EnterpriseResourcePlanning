using ERP.Messaging.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("OutboxMessages");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        builder.Property(o => o.Type).HasMaxLength(300).IsRequired();
        builder.Property(o => o.Payload).HasColumnType("jsonb").IsRequired();
        builder.Property(o => o.OccurredAt).IsRequired();
        builder.Property(o => o.ProcessedAt);
        builder.Property(o => o.RetryCount);
        builder.Property(o => o.NextAttemptAt);
        builder.Property(o => o.Error).HasMaxLength(2000);

        // The processor only looks at messages that are not processed yet, so index only those
        builder.HasIndex(o => o.OccurredAt)
            .HasFilter("\"ProcessedAt\" IS NULL")
            .HasDatabaseName("IX_OutboxMessages_Pending");
    }
}
