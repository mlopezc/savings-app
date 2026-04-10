using System.Text;

namespace SavingsApp.Api.Security;

public static class JwtConfiguration
{
    public const int MinimumKeyLengthBytes = 32;

    private const string DefaultDevKey = "super-secret-dev-key-change-me-123";
    private const string DefaultIssuer = "SavingsApp.Api";
    private const string DefaultAudience = "SavingsApp.Web";

    public static string GetKey(IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"] ?? DefaultDevKey;
        var keyLength = Encoding.UTF8.GetByteCount(key);

        if (keyLength < MinimumKeyLengthBytes)
        {
            throw new InvalidOperationException(
                $"JWT signing key must be at least {MinimumKeyLengthBytes} bytes for HS256. " +
                $"Current key length is {keyLength} bytes. Update Jwt:Key to a longer secret.");
        }

        return key;
    }

    public static string GetIssuer(IConfiguration configuration) =>
        configuration["Jwt:Issuer"] ?? DefaultIssuer;

    public static string GetAudience(IConfiguration configuration) =>
        configuration["Jwt:Audience"] ?? DefaultAudience;
}
