using Identity.Domain.Sessions;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.UserId).IsRequired();
        builder.HasIndex(s => s.UserId);

        builder.Property(s => s.IpAddress).HasMaxLength(45);     // an IPv6 address is at most 45 characters
        builder.Property(s => s.UserAgent).HasMaxLength(512);
        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.AbsoluteExpiresAt).IsRequired();
        builder.Property(s => s.RevokedAt);
        builder.Property(s => s.RevokeReason).HasConversion<string>().HasMaxLength(50);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.RefreshTokens)
            .WithOne()
            .HasForeignKey(t => t.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(s => s.RefreshTokens)
            .HasField("_refreshTokens")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(s => s.DomainEvents);
    }
}