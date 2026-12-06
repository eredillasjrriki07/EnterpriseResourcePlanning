using ERP.Messaging;
using ERP.Messaging.Outbox;
using ERP.SharedKernel.Time;
using Identity.Application.Abstractions;
using Identity.Contracts;
using Identity.Infrastructure.Audit;
using Identity.Infrastructure.Caching;
using Identity.Infrastructure.Credentials;
using Identity.Infrastructure.Emails;
using Identity.Infrastructure.Outbox;
using Identity.Infrastructure.Persistence;
using Identity.Infrastructure.Persistence.Queries;
using Identity.Infrastructure.Persistence.Repositories;
using Identity.Infrastructure.Startup;
using Identity.Infrastructure.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Identity.Infrastructure;

public static class DI
{
    public static IServiceCollection AddIdentityInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ---------- Options ----------
        services.AddOptions<JwtSigningOptions>()
            .Bind(configuration.GetSection(JwtSigningOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.PrivateKeyPem),
                "Identity:Jwt:PrivateKeyPem is missing. Keep the signing key in user secrets or an environment variable.")
            .ValidateOnStart();   // the app refuses to start without a signing key

        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.Configure<OutboxOptions>(configuration.GetSection(OutboxOptions.SectionName));

        // ---------- Shared building blocks ----------
        // TryAdd, because other modules register the same clock
        services.TryAddSingleton<IClock, SystemClock>();

        // ---------- Database ----------
        var connectionString = configuration.GetConnectionString("IdentityDb")
            ?? throw new InvalidOperationException("The connection string 'IdentityDb' is missing.");

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", IdentityDbContext.SchemaName)));

        // ---------- Unit of work and events ----------
        // PostCommitQueue is registered under both names, so the handlers and the UnitOfWork share ONE queue
        services.AddScoped<PostCommitQueue>();
        services.AddScoped<IPostCommitQueue>(provider => provider.GetRequiredService<PostCommitQueue>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // ---------- Repositories ----------
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();

        // ---------- Permission catalog and store ----------
        services.AddScoped<IPermissionCatalog, PermissionCatalog>();
        services.AddScoped<IPermissionStore, PermissionStore>();

        // ---------- Queries ----------
        // One class serves two interfaces, so both resolve to the same instance
        services.AddScoped<UserReadService>();
        services.AddScoped<IUserDirectory>(provider => provider.GetRequiredService<UserReadService>());
        services.AddScoped<IUserQueries>(provider => provider.GetRequiredService<UserReadService>());

        services.AddScoped<IRoleQueries, RoleQueries>();
        services.AddScoped<IAuditQueries, AuditQueries>();

        // ---------- Audit ----------
        services.AddScoped<IAuditWriter, AuditWriter>();

        // ---------- Credentials and security ----------
        services.AddSingleton<IPasswordHasher<CredentialRecord>, PasswordHasher<CredentialRecord>>();
        services.AddScoped<ICredentialService, CredentialService>();
        services.AddSingleton<IPasswordPolicy, PasswordPolicy>();
        services.AddSingleton<JwtKeys>();   // the Api also uses it, to validate tokens
        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<IOneTimeTokenService, OneTimeTokenService>();

        // ---------- Email ----------
        services.AddSingleton<IEmailSender, SmtpEmailSender>();

        // ---------- Caches (in memory, so they must be singletons) ----------
        services.AddMemoryCache();
        services.AddSingleton<IPermissionCache, InMemoryPermissionCache>();
        services.AddSingleton<IRevocationCache, InMemoryRevocationCache>();

        // ---------- Outbox ----------
        services.AddScoped<IOutbox, EfOutbox>();
        services.AddScoped<IEventBus, InProcessEventBus>();
        services.AddHostedService<OutboxProcessor>();

        // ---------- Startup work ----------
        services.AddScoped<IdentityInitializer>();

        return services;
    }
}