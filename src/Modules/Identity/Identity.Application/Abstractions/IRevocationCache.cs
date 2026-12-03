namespace Identity.Application.Abstractions;

public interface IRevocationCache
{
    bool IsUserDeactivated(Guid userId);
    bool IsSessionRevoked(Guid sessionId);

    void MarkUserDeactivated(Guid userId);
    void UnmarkUserDeactivated(Guid userId);

    // Only needs to be remembered while an access token of that session could still be alive
    void MarkSessionRevoked(Guid sessionId, TimeSpan remember);
}