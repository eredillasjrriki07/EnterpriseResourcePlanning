using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class BusinessPartnerConfiguration : IEntityTypeConfiguration<BusinessPartner>
{
    public void Configure(EntityTypeBuilder<BusinessPartner> builder)
    {
        builder.ConfigureAggregateRoot("BusinessPartners");

        builder.OwnsOne(p => p.PartnerCode, code =>
        {
            code.Property(c => c.Value).HasColumnName("PartnerCode").HasMaxLength(20).IsRequired();
            code.HasIndex(c => c.Value).IsUnique().HasDatabaseName(UniqueIndexes.PartnerCode);
        });
        builder.Navigation(p => p.PartnerCode).IsRequired();

        builder.Property(p => p.PartyType).AsName();
        builder.Property(p => p.LegalName).HasMaxLength(250).IsRequired();
        builder.Property(p => p.DisplayName).HasMaxLength(250).IsRequired();
        builder.Property(p => p.Status).AsName();
        builder.Property(p => p.Notes).HasMaxLength(2000);
        builder.Property(p => p.ExternalReference).HasMaxLength(100);

        builder.HasIndex(p => p.DisplayName);
        builder.HasIndex(p => p.LegalName);
        builder.HasIndex(p => p.ExternalReference);
        builder.HasIndex(p => p.UpdatedAt);

        builder.HasMany(p => p.Roles).WithOne().HasForeignKey(r => r.BusinessPartnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Addresses).WithOne().HasForeignKey(a => a.BusinessPartnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.ContactPoints).WithOne().HasForeignKey(c => c.BusinessPartnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(p => p.Identifiers).WithOne().HasForeignKey(i => i.BusinessPartnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(p => p.CustomerProfile).WithOne().HasForeignKey<CustomerProfile>(c => c.BusinessPartnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(p => p.SupplierProfile).WithOne().HasForeignKey<SupplierProfile>(s => s.BusinessPartnerId).OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Roles).HasField("_roles").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(p => p.Addresses).HasField("_addresses").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(p => p.ContactPoints).HasField("_contactPoints").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(p => p.Identifiers).HasField("_identifiers").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
