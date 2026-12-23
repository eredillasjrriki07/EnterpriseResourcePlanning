using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class PartyContactPointConfiguration : IEntityTypeConfiguration<PartyContactPoint>
{
    public void Configure(EntityTypeBuilder<PartyContactPoint> builder)
    {
        builder.ConfigureEntity("PartyContactPoints");

        builder.Property(c => c.Type).AsName();
        builder.Property(c => c.Value).HasMaxLength(300).IsRequired();
        builder.Property(c => c.Usage).AsName();
        builder.Property(c => c.IsPreferred).IsRequired();
        builder.Property(c => c.ValidFrom);
        builder.Property(c => c.ValidTo);

        // Not unique: several partners may share an office phone. It is for the duplicate check.
        builder.HasIndex(c => c.Value);
    }
}
