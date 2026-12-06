using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace Identity.Infrastructure.Tokens;

public sealed class JwtKeys : IDisposable
{
    private readonly ECDsa _ecdsa;

    public JwtKeys(IOptions<JwtSigningOptions> options)
    {
        var settings = options.Value;

        _ecdsa = ECDsa.Create();
        _ecdsa.ImportFromPem(settings.PrivateKeyPem);

        // ES256 means the P-256 curve (256-bit keys)
        if (_ecdsa.KeySize != 256)
            throw new InvalidOperationException("Identity:Jwt:PrivateKeyPem must be an ES256 (P-256) key.");

        SigningKey = new ECDsaSecurityKey(_ecdsa) { KeyId = settings.KeyId };   // the 'kid' in the token header
        SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.EcdsaSha256);
    }

    public ECDsaSecurityKey SigningKey { get; }

    public SigningCredentials SigningCredentials { get; }

    public void Dispose() => _ecdsa.Dispose();
}