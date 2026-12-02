using ERP.Messaging;
using Identity.Application.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PasswordPolicyOptions>(configuration.GetSection(PasswordPolicyOptions.SectionName));
        services.Configure<LockoutPolicyOptions>(configuration.GetSection(LockoutPolicyOptions.SectionName));
        services.Configure<TokenLifetimeOptions>(configuration.GetSection(TokenLifetimeOptions.SectionName));
        services.Configure<OneTimeLinkOptions>(configuration.GetSection(OneTimeLinkOptions.SectionName));
        services.Configure<PermissionCacheOptions>(configuration.GetSection(PermissionCacheOptions.SectionName));
        services.Configure<PagingOptions>(configuration.GetSection(PagingOptions.SectionName));

        var assembly = typeof(DependencyInjection).Assembly;

        services.Scan(scan => scan.FromAssemblies(assembly)
            // reactions to domain events (audit writer, session revoker, ...)
            .AddClasses(c => c.AssignableTo(typeof(IDomainEventHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            // use cases: DeactivateUserHandler, LoginHandler, ...
            .AddClasses(c => c.Where(t =>
                    t.Name.EndsWith("Handler") &&
                    !t.GetInterfaces().Any(i =>
                        i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>))))
                .AsSelf()
                .WithScopedLifetime());

        return services;
    }
}