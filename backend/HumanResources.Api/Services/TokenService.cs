using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HumanResources.Api.Models;

namespace HumanResources.Api.Services;

public sealed class TokenService
{
    private readonly byte[] _secret;
    private readonly TimeSpan _lifetime;

    public TokenService(IConfiguration configuration)
    {
        var secret = configuration["Jwt:Secret"]
            ?? "change-this-development-secret-before-production-use-12345";

        _secret = Encoding.UTF8.GetBytes(secret);

        _lifetime = int.TryParse(configuration["Jwt:Minutes"], out var minutes)
            ? TimeSpan.FromMinutes(minutes)
            : TimeSpan.FromHours(2);
    }

    public IssuedToken CreateToken(UserRecord user)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.Add(_lifetime);

        var header = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            alg = "HS256",
            typ = "JWT"
        }));

        var payload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object?>
        {
            ["sub"] = user.Id.ToString("D"),
            ["email"] = user.Email,
            ["name"] = user.FullName,
            ["role"] = user.Role,
            ["iat"] = now.ToUnixTimeSeconds(),
            ["exp"] = expiresAt.ToUnixTimeSeconds()
        }));

        var unsignedToken = $"{header}.{payload}";
        var signature = Sign(unsignedToken);

        return new IssuedToken($"{unsignedToken}.{signature}", expiresAt);
    }

    public TokenPrincipal? ValidateToken(string token)
    {
        var parts = token.Split('.');

        if (parts.Length != 3)
        {
            return null;
        }

        var expectedSignature = Sign($"{parts[0]}.{parts[1]}");
        var actualSignatureBytes = Encoding.UTF8.GetBytes(parts[2]);
        var expectedSignatureBytes = Encoding.UTF8.GetBytes(expectedSignature);

        if (actualSignatureBytes.Length != expectedSignatureBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(actualSignatureBytes, expectedSignatureBytes))
        {
            return null;
        }

        try
        {
            using var payload = JsonDocument.Parse(Base64UrlDecode(parts[1]));
            var root = payload.RootElement;

            if (!root.TryGetProperty("exp", out var expiresAtElement) ||
                expiresAtElement.GetInt64() < DateTimeOffset.UtcNow.ToUnixTimeSeconds() ||
                !root.TryGetProperty("sub", out var subjectElement) ||
                !Guid.TryParse(subjectElement.GetString(), out var userId) ||
                !root.TryGetProperty("email", out var emailElement))
            {
                return null;
            }

            return new TokenPrincipal(userId, emailElement.GetString() ?? string.Empty);
        }
        catch (JsonException)
        {
            return null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private string Sign(string value)
    {
        using var hmac = new HMACSHA256(_secret);
        return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(value)));
    }

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private static byte[] Base64UrlDecode(string value)
    {
        var paddedValue = value
            .Replace('-', '+')
            .Replace('_', '/');

        paddedValue += (paddedValue.Length % 4) switch
        {
            2 => "==",
            3 => "=",
            _ => string.Empty
        };

        return Convert.FromBase64String(paddedValue);
    }
}

public sealed record IssuedToken(string Value, DateTimeOffset ExpiresAt);

public sealed record TokenPrincipal(Guid UserId, string Email);
