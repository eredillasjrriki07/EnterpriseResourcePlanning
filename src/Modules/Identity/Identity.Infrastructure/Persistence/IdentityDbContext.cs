using ERP.Messaging.Outbox;
using Identity.Application.Audit;
using Identity.Domain.Roles;
using Identity.Domain.Sessions;
using Identity.Domain.Users;
using Identity.Infrastructure.Credentials;
using Identity.Infrastructure.Tokens;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    // All Identity tables live in their own schema. Other modules never read them.
    public const string SchemaName = "identity";

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<CredentialRecord> Credentials => Set<CredentialRecord>();
    public DbSet<PermissionEntry> Permissions => Set<PermissionEntry>();
    public DbSet<OneTimeTokenRecord> OneTimeTokens => Set<OneTimeTokenRecord>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);

        // Picks up every IEntityTypeConfiguration class in this project
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}