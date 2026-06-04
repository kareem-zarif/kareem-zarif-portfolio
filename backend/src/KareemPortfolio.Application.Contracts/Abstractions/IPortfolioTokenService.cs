namespace KareemPortfolio.Application.Contracts.Abstractions;

public interface IPortfolioTokenService
{
    string CreateToken(string subject, string userName, IReadOnlyCollection<string> permissions, DateTimeOffset expiresAtUtc);

    PortfolioTokenValidationResult ValidateToken(string token);
}

public sealed record PortfolioTokenValidationResult(
    bool IsValid,
    string? Subject,
    string? UserName,
    IReadOnlyList<string> Permissions,
    DateTimeOffset? ExpiresAtUtc);
