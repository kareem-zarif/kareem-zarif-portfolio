namespace KareemPortfolio.Domain.Errors;

public static class PortfolioErrorCodes
{
    public const string InvalidCulture = "Portfolio:InvalidCulture";
    public const string InvalidTheme = "Portfolio:InvalidTheme";
    public const string IdentityValidationFailed = "PortfolioIdentity:ValidationFailed";
    public const string AppShellValidationFailed = "AppShell:ValidationFailed";
    public const string HomePageValidationFailed = "HomePage:ValidationFailed";
    public const string InvalidCredentials = "Auth:InvalidCredentials";
    public const string AuthenticationNotConfigured = "Auth:NotConfigured";
    public const string Unexpected = "Common:Unexpected";
}
