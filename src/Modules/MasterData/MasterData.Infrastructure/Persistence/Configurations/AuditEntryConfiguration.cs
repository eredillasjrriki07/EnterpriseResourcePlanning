using MasterData.Application.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("AuditEntries");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.OccurredAt).IsRequired();
        builder.Property(a => a.ActorId);
        builder.Property(a => a.ActorName).HasMaxLength(200);
        builder.Property(a => a.Action).HasMaxLength(100).IsRequired();
        builder.Property(a => a.SubjectType).HasMaxLength(50).IsRequired();
        builder.Property(a => a.SubjectId);
        builder.Property(a => a.Outcome).HasMaxLength(20).IsRequired();
        builder.Property(a => a.EventId);
        builder.Property(a => a.IpAddress).HasMaxLength(45);
        builder.Property(a => a.UserAgent).HasMaxLength(512);
        builder.Property(a => a.CorrelationId).HasMaxLength(100);
        builder.Property(a => a.DetailsJson).HasColumnType("jsonb");

        // No foreign keys: audit history must survive whatever happens to the rows it describes
        builder.HasIndex(a => a.OccurredAt);
        builder.HasIndex(a => a.ActorId);
        builder.HasIndex(a => a.SubjectId);
        builder.HasIndex(a => a.Action);
    }
}
