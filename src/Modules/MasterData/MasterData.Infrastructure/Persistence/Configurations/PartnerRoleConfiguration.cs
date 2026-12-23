using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class PartnerRoleConfiguration : IEntityTypeConfiguration<PartnerRole>
{
    public void Configure(EntityTypeBuilder<PartnerRole> builder)
    {
        builder.ConfigureEntity("PartnerRoles");

        builder.Property(r => r.RoleType).AsName();
        builder.Property(r => r.Status).AsName();
        builder.Property(r => r.ActivatedAt).IsRequired();
        builder.Property(r => r.DeactivatedAt);

        builder.HasIndex(r => new { r.BusinessPartnerId, r.RoleType }).IsUnique().HasDatabaseName(UniqueIndexes.PartnerRole);
    }
}
