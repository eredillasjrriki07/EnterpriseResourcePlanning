using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Application.Common;
using Identity.Application.Options;
using Identity.Domain.Roles;
using Identity.Domain.Scopes;
using Identity.Domain.Users;
using Microsoft.Extensions.Options;

namespace Identity.Application.Startup;

public sealed class BootstrapAdminSeeder(
    IUserRepository users,
    IRoleRepository roles,
    ICredentialService credentials,
    IPasswordPolicy passwordPolicy,
    IClock clock,
    IOptions<BootstrapAdminOptions> options
)
{
    public async Task RunAsync(CancellationToken ct)
    {
        if (await users.AnyAsync(ct))
            return;   // only when the system has no users at all

        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
            throw new InvalidOperationException(
                "No users exist, and the first admin is not configured. " +
                "Set Identity:Bootstrap:Email and Identity:Bootstrap:Password.");

        var email = Email.Create(settings.Email);

        var problems = passwordPolicy.Validate(settings.Password, email.Value);
        if (problems.Count > 0)
            throw new InvalidOperationException(
                "The bootstrap password breaks the password policy: " + string.Join(" ", problems));

        var superAdmin = await roles.GetByNameAsync(SystemRoles.SuperAdmin, ct)
            ?? throw new InvalidOperationException("The Super Admin role is missing. Seed the roles first.");

        var now = clock.UtcNow;

        // Active straight away, with MustChangePassword on
        var user = User.CreateBootstrapAdmin(
            email,
            string.IsNullOrWhiteSpace(settings.DisplayName) ? "Super Admin" : settings.DisplayName,
            now
        );

        user.AssignRole(superAdmin.Id, Scope.Global, SystemActor.Id, now);

        users.Add(user);
        await credentials.CreateAsync(user.Id, ct);
        await credentials.SetPasswordAsync(user.Id, settings.Password, ct);
    }
}