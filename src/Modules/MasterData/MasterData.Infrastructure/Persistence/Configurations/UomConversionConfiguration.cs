using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class UomConversionConfiguration : IEntityTypeConfiguration<UomConversion>
{
    public void Configure(EntityTypeBuilder<UomConversion> builder)
    {
        builder.ConfigureAggregateRoot("UomConversions");

        builder.Property(c => c.Numerator).HasColumnType("numeric").IsRequired();   // exact, never rounded
        builder.Property(c => c.Denominator).HasColumnType("numeric").IsRequired();
        builder.Property(c => c.EffectiveFrom).IsRequired();
        builder.Property(c => c.EffectiveTo);
        builder.Property(c => c.Status).AsName();

        builder.HasIndex(c => new { c.FromUomId, c.ToUomId, c.EffectiveFrom });

        builder.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(c => c.FromUomId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(c => c.ToUomId).OnDelete(DeleteBehavior.Restrict);
    }
}
