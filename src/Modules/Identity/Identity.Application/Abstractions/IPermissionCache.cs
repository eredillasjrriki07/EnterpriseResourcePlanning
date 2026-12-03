using System.Diagnostics.CodeAnalysis;

namespace Identity.Application.Abstractions;

public interface IPermissionCache
{
    bool TryGet(Guid userId, [NotNullWhen(true)] out IReadOnlySet<string>? permissions);
    void Set(Guid userId, IReadOnlySet<string> permissions, TimeSpan ttl);
    void Invalidate(Guid userId);
    void InvalidateAll();   // used when a role's permissions change
}