using System.Security.Claims;
using System.Text.Encodings.Web;
using KareemPortfolio.Application.Contracts.Abstractions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace KareemPortfolio.HttpApi.Authentication;

public sealed class PortfolioAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "PortfolioJwt";

    private readonly IPortfolioTokenService _tokenService;

    public PortfolioAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IPortfolioTokenService tokenService)
        : base(options, logger, encoder)
    {
        _tokenService = tokenService;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authorizationHeader = Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(authorizationHeader) ||
            !authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var token = authorizationHeader["Bearer ".Length..].Trim();
        var result = _tokenService.ValidateToken(token);
        if (!result.IsValid || string.IsNullOrWhiteSpace(result.Subject))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid bearer token."));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.Subject),
            new(ClaimTypes.Name, result.UserName ?? result.Subject)
        };

        claims.AddRange(result.Permissions.Select(permission => new Claim("permission", permission)));

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
