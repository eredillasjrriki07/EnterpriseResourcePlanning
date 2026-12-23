using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class PartyIdentifierConfiguration : IEntityTypeConfiguration<PartyIdentifier>
{
    public void Configure(EntityTypeBuilder<PartyIdentifier> builder)
    {
        builder.ConfigureEntity("PartyIdentifiers");

        builder.Property(i => i.Type).AsName();
        builder.Property(i => i.IssuingCountry).HasMaxLength(2).IsRequired();
        builder.Property(i => i.NormalizedValue).HasMaxLength(60).IsRequired();
        builder.Property(i => i.DisplayValue).HasMaxLength(60).IsRequired();
        builder.Property(i => i.ValidFrom);
        builder.Property(i => i.ValidTo);

        builder.HasIndex(i => new { i.BusinessPartnerId, i.Type, i.IssuingCountry, i.NormalizedValue })
            .IsUnique()
            .HasDatabaseName(UniqueIndexes.PartnerIdentifier);

        // Between partners it is not unique here: MasterData:PartnerIdentifiers decides that per type and country
        builder.HasIndex(i => i.NormalizedValue);
    }
}
