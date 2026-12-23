using MasterData.Domain.BusinessPartners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class PartyRelationshipConfiguration : IEntityTypeConfiguration<PartyRelationship>
{
    public void Configure(EntityTypeBuilder<PartyRelationship> builder)
    {
        builder.ConfigureAggregateRoot("PartyRelationships");

        builder.Property(r => r.RelationshipType).AsName();
        builder.Property(r => r.ValidFrom);
        builder.Property(r => r.ValidTo);

        builder.HasIndex(r => new { r.FromPartyId, r.ToPartyId, r.RelationshipType })
            .IsUnique()
            .HasDatabaseName(UniqueIndexes.Relationship);

        builder.HasOne<BusinessPartner>().WithMany().HasForeignKey(r => r.FromPartyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<BusinessPartner>().WithMany().HasForeignKey(r => r.ToPartyId).OnDelete(DeleteBehavior.Restrict);
    }
}
