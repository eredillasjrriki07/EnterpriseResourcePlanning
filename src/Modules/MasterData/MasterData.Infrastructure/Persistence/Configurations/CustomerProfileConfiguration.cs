using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ConfigureEntity("CustomerProfiles");

        builder.Property(c => c.Segment).HasMaxLength(100);
        builder.HasIndex(c => c.Segment);

        builder.HasOne<PartyAddress>().WithMany().HasForeignKey(c => c.DefaultBillToAddressId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PartyAddress>().WithMany().HasForeignKey(c => c.DefaultShipToAddressId).OnDelete(DeleteBehavior.Restrict);
    }
}
