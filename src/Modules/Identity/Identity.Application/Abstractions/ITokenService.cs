namespace Identity.Application.Abstractions;

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);
public sealed record NewRefreshToken(string RawValue, string Hash); // raw goes to the client, hash to the database

public interface ITokenService
{
    AccessToken CreateAccessToken(Guid userId, Guid sessionId, bool passwordChangeRequired);
    NewRefreshToken CreateRefreshToken();
    string HashRefreshToken(string rawToken);
}