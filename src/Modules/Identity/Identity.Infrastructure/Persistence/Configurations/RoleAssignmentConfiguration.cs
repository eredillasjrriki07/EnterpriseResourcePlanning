using Identity.Domain.Roles;
using Identity.Domain.Scopes;
using Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class RoleAssignmentConfiguration : IEntityTypeConfiguration<RoleAssignment>
{
    public void Configure(EntityTypeBuilder<RoleAssignment> builder)
    {
        builder.ToTable("RoleAssignments");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property<Guid>("UserId");   // the foreign key to Users (a shadow property)
        builder.Property(a => a.RoleId).IsRequired();

        // The scope is ONE column: "Global", or "Warehouse:<guid>" in Phase 2.
        // One column means the unique index below also stops duplicate Global assignments.
        builder.Property(a => a.Scope)
            .HasConversion(
                scope => ScopeText.ToText(scope),
                text => ScopeText.FromText(text),
                new ValueComparer<Scope>(
                    (a, b) => object.Equals(a, b),
                    scope => scope.GetHashCode(),
                    scope => scope))   // a Scope never changes, so the same instance is a valid copy
            .HasColumnName("Scope")
            .HasMaxLength(200)
            .IsRequired();

        // "No duplicate (user, role, scope)"
        builder.HasIndex("UserId", nameof(RoleAssignment.RoleId), nameof(RoleAssignment.Scope))
            .IsUnique()
            .HasDatabaseName(UniqueIndexes.RoleAssignment);

        builder.HasIndex(a => a.RoleId);

        // A role that is in use can't be deleted
        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(a => a.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal static class ScopeText
{
    public static string ToText(Scope scope) =>
        scope.IsGlobal ? Scope.GlobalType : $"{scope.Type}:{scope.Id}";

    public static Scope FromText(string text)
    {
        if (text == Scope.GlobalType)
            return Scope.Global;

        var separator = text.LastIndexOf(':');
        return Scope.For(text[..separator], Guid.Parse(text[(separator + 1)..]));
    }
}