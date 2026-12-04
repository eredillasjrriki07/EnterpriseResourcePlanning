using Identity.Application.Abstractions;

namespace Identity.Application.Startup;

public sealed class IdentityStartup(
    PermissionCatalogSync catalogSync,
    SystemRoleSeeder roleSeeder,
    BootstrapAdminSeeder adminSeeder,
    IUnitOfWork uow
)
{
    public async Task RunAsync(CancellationToken ct)
    {
        var catalog = await catalogSync.RunAsync(ct);
        await roleSeeder.RunAsync(catalog, ct);
        await uow.SaveChangesAsync(ct);   // the catalog and the system roles are saved together

        await adminSeeder.RunAsync(ct);   // needs the Super Admin role to exist in the database
        await uow.SaveChangesAsync(ct);   // the first admin and the credential row are saved together
    }
}