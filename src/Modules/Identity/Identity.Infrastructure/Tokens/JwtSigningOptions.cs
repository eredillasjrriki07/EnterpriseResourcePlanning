namespace Identity.Infrastructure.Tokens;

public sealed class JwtSigningOptions
{
    public const string SectionName = "Identity:Jwt";

    public string KeyId { get; set; } = "identity-key-1";      // goes in the token's 'kid' header
    public string PrivateKeyPem { get; set; } = string.Empty;  // ES256 (P-256) private key. Keep it in secrets.
}