namespace KareemPortfolio.Application.Contracts.Authentication;

public sealed class PortfolioAuthenticationOptions
{
    public const string SectionName = "Authentication";

    public string Issuer { get; set; } = "KareemPortfolio";

    public string Audience { get; set; } = "KareemPortfolio.Frontend";

    public string SigningKey { get; set; } = string.Empty;

    public string AdminUserName { get; set; } = string.Empty;

    public string AdminPassword { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 60;
}
