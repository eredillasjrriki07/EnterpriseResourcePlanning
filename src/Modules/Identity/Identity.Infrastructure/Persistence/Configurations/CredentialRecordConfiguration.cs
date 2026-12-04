using Identity.Domain.Users;
using Identity.Infrastructure.Credentials;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class CredentialRecordConfiguration : IEntityTypeConfiguration<CredentialRecord>
{
    public void Configure(EntityTypeBuilder<CredentialRecord> builder)
    {
        builder.ToTable("Credentials");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();   // the id is the user's id

        builder.Property(c => c.PasswordHash).HasMaxLength(500);
        builder.Property(c => c.SecurityStamp).HasMaxLength(64).IsRequired();

        // Shared primary key: the credential row can't exist without its user.
        // The User class has no navigation to it, so the domain doesn't know this table exists.
        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<CredentialRecord>(c => c.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}