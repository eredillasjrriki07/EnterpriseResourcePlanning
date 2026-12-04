using Identity.Domain.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();

        builder.Property(r => r.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(r => r.Name).IsUnique().HasDatabaseName(UniqueIndexes.RoleName);

        builder.Property(r => r.Description).HasMaxLength(500).IsRequired();
        builder.Property(r => r.IsSystem).IsRequired();

        // The permission codes of the role, in their own table: one row per (role, code)
        builder.OwnsMany(r => r.Permissions, permissions =>
        {
            permissions.ToTable("RolePermissions");
            permissions.WithOwner().HasForeignKey("RoleId");

            permissions.Property(p => p.Value)
                .HasColumnName("Code")
                .HasMaxLength(100)
                .IsRequired();

            permissions.HasKey("RoleId", nameof(PermissionCode.Value));
        });

        builder.Navigation(r => r.Permissions)
            .HasField("_permissions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property<uint>("xmin")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.Ignore(r => r.DomainEvents);
    }
}