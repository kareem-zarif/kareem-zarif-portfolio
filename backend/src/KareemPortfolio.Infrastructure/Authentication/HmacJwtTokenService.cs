using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.Authentication;
using Microsoft.Extensions.Options;

namespace KareemPortfolio.Infrastructure.Authentication;

public sealed class HmacJwtTokenService : IPortfolioTokenService
{
    private readonly PortfolioAuthenticationOptions _options;

    public HmacJwtTokenService(IOptions<PortfolioAuthenticationOptions> options)
    {
        _options = options.Value;
    }

    public string CreateToken(
        string subject,
        string userName,
        IReadOnlyCollection<string> permissions,
        DateTimeOffset expiresAtUtc)
    {
        var header = new Dictionary<string, object>
        {
            ["alg"] = "HS256",
            ["typ"] = "JWT"
        };

        var payload = new Dictionary<string, object>
        {
            ["sub"] = subject,
            ["name"] = userName,
            ["iss"] = _options.Issuer,
            ["aud"] = _options.Audience,
            ["iat"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            ["exp"] = expiresAtUtc.ToUnixTimeSeconds(),
            ["permissions"] = permissions
        };

        var unsignedToken = $"{EncodeJson(header)}.{EncodeJson(payload)}";
        var signature = Sign(unsignedToken);

        return $"{unsignedToken}.{signature}";
    }

    public PortfolioTokenValidationResult ValidateToken(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return Invalid();
        }

        var unsignedToken = $"{parts[0]}.{parts[1]}";
        var expectedSignature = Sign(unsignedToken);
        if (!FixedTimeEquals(parts[2], expectedSignature))
        {
            return Invalid();
        }

        using var document = JsonDocument.Parse(Encoding.UTF8.GetString(Decode(parts[1])));
        var root = document.RootElement;

        if (!TryReadString(root, "iss", out var issuer) ||
            !TryReadString(root, "aud", out var audience) ||
            !TryReadString(root, "sub", out var subject) ||
            !TryReadString(root, "name", out var userName) ||
            !TryReadInt64(root, "exp", out var exp) ||
            !string.Equals(issuer, _options.Issuer, StringComparison.Ordinal) ||
            !string.Equals(audience, _options.Audience, StringComparison.Ordinal))
        {
            return Invalid();
        }

        var expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(exp);
        if (expiresAtUtc <= DateTimeOffset.UtcNow)
        {
            return Invalid();
        }

        var permissions = ReadPermissions(root);
        return new PortfolioTokenValidationResult(true, subject, userName, permissions, expiresAtUtc);
    }

    private string Sign(string value)
    {
        var keyBytes = Encoding.UTF8.GetBytes(_options.SigningKey);
        using var hmac = new HMACSHA256(keyBytes);
        return Encode(hmac.ComputeHash(Encoding.UTF8.GetBytes(value)));
    }

    private static string EncodeJson(object value)
    {
        return Encode(JsonSerializer.SerializeToUtf8Bytes(value));
    }

    private static string Encode(byte[] value)
    {
        return Convert.ToBase64String(value)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static byte[] Decode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
        return Convert.FromBase64String(padded);
    }

    private static bool FixedTimeEquals(string left, string right)
    {
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(left),
            Encoding.UTF8.GetBytes(right));
    }

    private static bool TryReadString(JsonElement root, string propertyName, out string value)
    {
        value = string.Empty;
        if (!root.TryGetProperty(propertyName, out var property) ||
            property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = property.GetString() ?? string.Empty;
        return value.Length > 0;
    }

    private static bool TryReadInt64(JsonElement root, string propertyName, out long value)
    {
        value = 0;
        return root.TryGetProperty(propertyName, out var property) && property.TryGetInt64(out value);
    }

    private static IReadOnlyList<string> ReadPermissions(JsonElement root)
    {
        if (!root.TryGetProperty("permissions", out var permissions) ||
            permissions.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return permissions
            .EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Cast<string>()
            .ToArray();
    }

    private static PortfolioTokenValidationResult Invalid()
    {
        return new PortfolioTokenValidationResult(false, null, null, [], null);
    }
}
