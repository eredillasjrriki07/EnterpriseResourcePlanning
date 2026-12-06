using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Identity.Infrastructure.Tokens;

internal static class TokenHashing
{
    // 32 random bytes written in a form that is safe in a cookie, a JSON body, or a URL
    public static string NewRandomToken() =>
        Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    // SHA-256 written in hex: always 64 characters. Enough for tokens, because they are random,
    // so unlike a password they don't need a slow hash.
    public static string Sha256Hex(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}