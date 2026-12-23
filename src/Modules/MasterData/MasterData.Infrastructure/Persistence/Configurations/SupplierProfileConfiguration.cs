using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class SupplierProfileConfiguration : IEntityTypeConfiguration<SupplierProfile>
{
    public void Configure(EntityTypeBuilder<SupplierProfile> builder)
    {
        builder.ConfigureEntity("SupplierProfiles");

        builder.Property(s => s.Classification).HasMaxLength(100);
        builder.HasIndex(s => s.Classification);

        builder.HasOne<PartyAddress>().WithMany().HasForeignKey(s => s.DefaultRemitToAddressId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PartyAddress>().WithMany().HasForeignKey(s => s.DefaultOrderAddressId).OnDelete(DeleteBehavior.Restrict);
    }
}
