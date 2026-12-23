using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MasterData.Infrastructure.Persistence;

// Used only by the "dotnet ef" tools, so migrations can be created without starting the application.
public sealed class MasterDataDbContextFactory : IDesignTimeDbContextFactory<MasterDataDbContext>
{
    public MasterDataDbContext CreateDbContext(string[] args)
    {
        // The same variable and the same fallback as IdentityDbContextFactory: it is the same database.
        var connectionString =
            Environment.GetEnvironmentVariable($"ConnectionStrings__{MasterDataDbContext.ConnectionStringName}")
            ?? "Host=localhost;Port=5432;Database=erp;Username=postgres;Password=admin";

        var options = new DbContextOptionsBuilder<MasterDataDbContext>()
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", MasterDataDbContext.SchemaName))
            .Options;

        return new MasterDataDbContext(options);
    }
}
