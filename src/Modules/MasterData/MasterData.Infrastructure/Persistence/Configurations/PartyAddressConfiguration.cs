using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class PartyAddressConfiguration : IEntityTypeConfiguration<PartyAddress>
{
    public void Configure(EntityTypeBuilder<PartyAddress> builder)
    {
        builder.ConfigureEntity("PartyAddresses");

        builder.Property(a => a.Type).AsName();
        builder.Property(a => a.Addressee).HasMaxLength(200);
        builder.Property(a => a.Line1).HasMaxLength(200).IsRequired();
        builder.Property(a => a.Line2).HasMaxLength(200);
        builder.Property(a => a.Line3).HasMaxLength(200);
        builder.Property(a => a.City).HasMaxLength(100).IsRequired();
        builder.Property(a => a.AdminArea).HasMaxLength(100);
        builder.Property(a => a.PostalCode).HasMaxLength(20);
        builder.Property(a => a.CountryCode).HasMaxLength(2).IsRequired();
        builder.Property(a => a.DeliveryInstructions).HasMaxLength(500);
        builder.Property(a => a.ValidFrom);
        builder.Property(a => a.ValidTo);
        builder.Property(a => a.IsDefault).IsRequired();

        builder.HasIndex(a => a.CountryCode);
    }
}
