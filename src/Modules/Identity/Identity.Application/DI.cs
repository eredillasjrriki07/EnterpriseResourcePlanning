using ERP.Messaging;
using Identity.Application.Abstractions;
using Identity.Application.Audit;
using Identity.Application.Auth;
using Identity.Application.Common;
using Identity.Application.Emails;
using Identity.Application.EventHandlers;
using Identity.Application.Me;
using Identity.Application.Options;
using Identity.Application.Permissions;
using Identity.Application.RoleAssignments;
using Identity.Application.Roles;
using Identity.Application.Sessions;
using Identity.Application.Startup;
using Identity.Application.Users;
using Identity.Contracts.Permissions;
using Identity.Domain.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityApplication(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ---------- Options ----------
        services.Configure<PasswordPolicyOptions>(configuration.GetSection(PasswordPolicyOptions.SectionName));
        services.Configure<LockoutPolicyOptions>(configuration.GetSection(LockoutPolicyOptions.SectionName));
        services.Configure<TokenLifetimeOptions>(configuration.GetSection(TokenLifetimeOptions.SectionName));
        services.Configure<OneTimeLinkOptions>(configuration.GetSection(OneTimeLinkOptions.SectionName));
        services.Configure<PermissionCacheOptions>(configuration.GetSection(PermissionCacheOptions.SectionName));
        services.Configure<PagingOptions>(configuration.GetSection(PagingOptions.SectionName));
        services.Configure<BootstrapAdminOptions>(configuration.GetSection(BootstrapAdminOptions.SectionName));

        // ---------- Helpers ----------
        services.AddScoped<SuperAdminGuard>();
        services.AddScoped<PrivilegeGuard>();
        services.AddScoped<PermissionCodeParser>();
        services.AddScoped<IPermissionResolver, PermissionResolver>();
        services.AddSingleton<IPermissionProvider, IdentityPermissionProvider>();

        // ---------- Startup ----------
        services.AddScoped<PermissionCatalogSync>();
        services.AddScoped<SystemRoleSeeder>();
        services.AddScoped<BootstrapAdminSeeder>();
        services.AddScoped<IdentityStartup>();

        // ---------- Use cases: Auth ----------
        services.AddScoped<LoginHandler>();
        services.AddScoped<RefreshHandler>();
        services.AddScoped<LogoutHandler>();
        services.AddScoped<LogoutAllHandler>();
        services.AddScoped<AcceptInvitationHandler>();
        services.AddScoped<ForgotPasswordHandler>();
        services.AddScoped<ResetPasswordHandler>();
        services.AddScoped<ChangePasswordHandler>();
        services.AddScoped<CheckLinkHandler>();

        // ---------- Use cases: Users ----------
        services.AddScoped<InviteUserHandler>();
        services.AddScoped<ResendInvitationHandler>();
        services.AddScoped<UpdateUserHandler>();
        services.AddScoped<DeactivateUserHandler>();
        services.AddScoped<ReactivateUserHandler>();
        services.AddScoped<UnlockUserHandler>();
        services.AddScoped<SearchUsersHandler>();
        services.AddScoped<GetUserHandler>();

        // ---------- Use cases: Role assignments ----------
        services.AddScoped<AssignRoleHandler>();
        services.AddScoped<RevokeRoleAssignmentHandler>();

        // ---------- Use cases: Sessions ----------
        services.AddScoped<RevokeUserSessionsHandler>();
        services.AddScoped<RevokeUserSessionByIdHandler>();
        services.AddScoped<GetUserSessionsHandler>();
        services.AddScoped<RevokeMySessionHandler>();

        // ---------- Use cases: Roles and permissions ----------
        services.AddScoped<CreateRoleHandler>();
        services.AddScoped<UpdateRoleHandler>();
        services.AddScoped<DeleteRoleHandler>();
        services.AddScoped<SetRolePermissionsHandler>();
        services.AddScoped<SearchRolesHandler>();
        services.AddScoped<GetRoleHandler>();
        services.AddScoped<GetPermissionsHandler>();

        // ---------- Use cases: Me and audit ----------
        services.AddScoped<GetMeHandler>();
        services.AddScoped<GetMySessionsHandler>();
        services.AddScoped<SearchAuditLogsHandler>();
        services.AddScoped<RecordAccessDeniedHandler>();

        // ---------- Domain event handlers ----------
        // Audit writer: every Phase 1 event
        services.AddScoped<IDomainEventHandler<UserInvited>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<InvitationResent>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UserActivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UserProfileUpdated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UserDeactivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UserReactivated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<UserUnlocked>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RoleAssigned>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RoleRevoked>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RoleCreated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RoleUpdated>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RoleDeleted>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RolePermissionsChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<PasswordChanged>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<PasswordResetRequested>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<LoginSucceeded>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<LoginFailed>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<AccountLocked>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<SessionRevoked>, AuditEventHandler>();
        services.AddScoped<IDomainEventHandler<RefreshTokenReuseDetected>, AuditEventHandler>();

        // Email notifier, step 1: queue the email in the outbox
        services.AddScoped<IDomainEventHandler<UserInvited>, EmailQueueingHandler>();
        services.AddScoped<IDomainEventHandler<InvitationResent>, EmailQueueingHandler>();
        services.AddScoped<IDomainEventHandler<PasswordResetRequested>, EmailQueueingHandler>();
        services.AddScoped<IDomainEventHandler<PasswordChanged>, EmailQueueingHandler>();
        services.AddScoped<IDomainEventHandler<AccountLocked>, EmailQueueingHandler>();

        // Cache invalidator (acts after the commit)
        services.AddScoped<IDomainEventHandler<UserDeactivated>, CacheInvalidationHandler>();
        services.AddScoped<IDomainEventHandler<UserReactivated>, CacheInvalidationHandler>();
        services.AddScoped<IDomainEventHandler<RoleAssigned>, CacheInvalidationHandler>();
        services.AddScoped<IDomainEventHandler<RoleRevoked>, CacheInvalidationHandler>();
        services.AddScoped<IDomainEventHandler<RolePermissionsChanged>, CacheInvalidationHandler>();
        services.AddScoped<IDomainEventHandler<SessionRevoked>, CacheInvalidationHandler>();

        // Session revoker
        services.AddScoped<IDomainEventHandler<UserDeactivated>, RevokeSessionsOnUserDeactivated>();

        // Integration events for other modules (through the outbox)
        services.AddScoped<IDomainEventHandler<UserActivated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<UserReactivated>, IntegrationEventPublisher>();
        services.AddScoped<IDomainEventHandler<UserDeactivated>, IntegrationEventPublisher>();

        // ---------- Integration event handlers (run after the commit, from the outbox) ----------
        // Email notifier, step 2: create the link and send the email
        services.AddScoped<IIntegrationEventHandler<SendEmailRequested>, EmailNotifier>();

        return services;
    }
}