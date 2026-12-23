using MasterData.Domain.Items;
using MasterData.Domain.UoM;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MasterData.Infrastructure.Persistence.Configurations;

public sealed class ItemUomConversionConfiguration : IEntityTypeConfiguration<ItemUomConversion>
{
    public void Configure(EntityTypeBuilder<ItemUomConversion> builder)
    {
        builder.ConfigureEntity("ItemUomConversions");

        // numeric without a scale: a factor is kept exactly as entered, never rounded
        builder.Property(c => c.Numerator).HasColumnType("numeric").IsRequired();
        builder.Property(c => c.Denominator).HasColumnType("numeric").IsRequired();
        builder.Property(c => c.Label).HasMaxLength(100);

        builder.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(c => c.FromUomId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(c => c.ToUomId).OnDelete(DeleteBehavior.Restrict);
    }
}
