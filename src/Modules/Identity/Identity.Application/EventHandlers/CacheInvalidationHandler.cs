using ERP.Messaging;
using Identity.Application.Abstractions;
using Identity.Application.Options;
using Identity.Domain.Events;
using Microsoft.Extensions.Options;

namespace Identity.Application.EventHandlers;

public sealed class CacheInvalidationHandler(
    IPostCommitQueue postCommit,
    IPermissionCache permissions,
    IRevocationCache revocations,
    IOptions<TokenLifetimeOptions> tokenOptions
) : IDomainEventHandler<UserDeactivated>,
    IDomainEventHandler<UserReactivated>,
    IDomainEventHandler<RoleAssigned>,
    IDomainEventHandler<RoleRevoked>,
    IDomainEventHandler<RolePermissionsChanged>,
    IDomainEventHandler<SessionRevoked>
{
    public Task HandleAsync(UserDeactivated e, CancellationToken ct) =>
        AfterCommit(() =>
        {
            revocations.MarkUserDeactivated(e.UserId);   // their access tokens stop working right away
            permissions.Invalidate(e.UserId);
        });

    public Task HandleAsync(UserReactivated e, CancellationToken ct) =>
        AfterCommit(() =>
        {
            revocations.UnmarkUserDeactivated(e.UserId);
            permissions.Invalidate(e.UserId);
        });

    public Task HandleAsync(RoleAssigned e, CancellationToken ct) =>
        AfterCommit(() => permissions.Invalidate(e.UserId));

    public Task HandleAsync(RoleRevoked e, CancellationToken ct) =>
        AfterCommit(() => permissions.Invalidate(e.UserId));

    public Task HandleAsync(RolePermissionsChanged e, CancellationToken ct) =>
        AfterCommit(() => permissions.InvalidateAll());   // every user with that role is affected

    public Task HandleAsync(SessionRevoked e, CancellationToken ct) =>
        AfterCommit(() =>
        {
            // An access token lives at most AccessTokenLifetime, plus a minute for clock differences
            var remember = tokenOptions.Value.AccessTokenLifetime + TimeSpan.FromMinutes(1);
            revocations.MarkSessionRevoked(e.SessionId, remember);
        });

    private Task AfterCommit(Action action)
    {
        postCommit.Enqueue(_ =>
        {
            action();
            return Task.CompletedTask;
        });

        return Task.CompletedTask;
    }
}