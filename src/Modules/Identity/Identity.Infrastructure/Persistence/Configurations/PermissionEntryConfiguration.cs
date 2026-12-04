using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class PermissionEntryConfiguration : IEntityTypeConfiguration<PermissionEntry>
{
    public void Configure(EntityTypeBuilder<PermissionEntry> builder)
    {
        builder.ToTable("Permissions");

        builder.HasKey(p => p.Code);
        builder.Property(p => p.Code).HasMaxLength(100);
        builder.Property(p => p.Description).HasMaxLength(500).IsRequired();
        builder.Property(p => p.IsObsolete).IsRequired();
    }
}