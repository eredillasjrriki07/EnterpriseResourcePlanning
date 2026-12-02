namespace Identity.Contracts;

public enum UserDirectoryStatus { Invited, Active, Deactivated }

public sealed record UserSummary(Guid Id, string DisplayName, UserDirectoryStatus Status);

// Read-only. Other modules use it for "created by" and "approved by" displays.
public interface IUserDirectory
{
    Task<UserSummary?> GetAsync(Guid userId, CancellationToken ct);
    Task<IReadOnlyDictionary<Guid, UserSummary>> GetManyAsync(IEnumerable<Guid> userIds, CancellationToken ct);
}
