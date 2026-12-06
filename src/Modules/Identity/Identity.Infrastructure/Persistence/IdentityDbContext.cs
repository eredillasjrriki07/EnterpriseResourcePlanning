using ERP.Messaging.Outbox;
using Identity.Application.Audit;
using Identity.Application.Common;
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

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        await FillActorEmailSnapshotsAsync(cancellationToken);
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    // Audit entries keep a copy of the actor's email as it was at the time of the action,
    // so the history stays readable even if the user is renamed or deactivated later.
    private async Task FillActorEmailSnapshotsAsync(CancellationToken ct)
    {
        var pending = ChangeTracker.Entries<AuditEntry>()
            .Where(entry => entry.State == EntityState.Added)
            .Select(entry => entry.Entity)
            .Where(entry => entry.ActorId != null && entry.ActorEmail == null)
            .ToList();

        if (pending.Count == 0)
            return;

        var actorIds = pending.Select(entry => entry.ActorId!.Value).Distinct().ToList();

        // Users added in this same unit of work are not in the database yet
        var emails = Users.Local
            .Where(user => actorIds.Contains(user.Id))
            .ToDictionary(user => user.Id, user => user.Email.Value);

        var missing = actorIds
            .Where(id => id != SystemActor.Id && !emails.ContainsKey(id))
            .ToList();

        if (missing.Count > 0)
        {
            var rows = await Users.AsNoTracking()
                .Where(user => missing.Contains(user.Id))
                .Select(user => new { user.Id, Email = user.Email.Value })
                .ToListAsync(ct);

            foreach (var row in rows)
                emails[row.Id] = row.Email;
        }

        foreach (var entry in pending)
        {
            var actorId = entry.ActorId!.Value;

            if (actorId == SystemActor.Id)
                entry.ActorEmail = SystemActor.Name;
            else if (emails.TryGetValue(actorId, out var email))
                entry.ActorEmail = email;
        }
    }
}