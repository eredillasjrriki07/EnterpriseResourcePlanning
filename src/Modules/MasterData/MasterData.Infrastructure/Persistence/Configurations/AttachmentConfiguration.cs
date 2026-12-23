using MasterData.Domain.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ConfigureAggregateRoot("Attachments");

        builder.Property(a => a.OwnerType).AsName();
        builder.Property(a => a.OwnerId).IsRequired();   // a partner or an item, so there is no foreign key
        builder.Property(a => a.FileName).HasMaxLength(255).IsRequired();
        builder.Property(a => a.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(a => a.SizeBytes).IsRequired();
        builder.Property(a => a.StorageKey).HasMaxLength(500).IsRequired();
        builder.Property(a => a.Checksum).HasMaxLength(128).IsRequired();
        builder.Property(a => a.Description).HasMaxLength(500);

        builder.HasIndex(a => new { a.OwnerType, a.OwnerId });
        builder.HasIndex(a => a.StorageKey).IsUnique();
    }
}
