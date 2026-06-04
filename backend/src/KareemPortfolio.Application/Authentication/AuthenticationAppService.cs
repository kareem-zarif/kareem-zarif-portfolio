using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.Authentication;
using KareemPortfolio.Application.Contracts.Permissions;
using KareemPortfolio.Domain.Errors;
using KareemPortfolio.Domain.Exceptions;
using Microsoft.Extensions.Options;

namespace KareemPortfolio.Application.Authentication;

public sealed class AuthenticationAppService : IAuthenticationAppService
{
    private readonly PortfolioAuthenticationOptions _options;
    private readonly IPortfolioTokenService _tokenService;

    public AuthenticationAppService(
        IOptions<PortfolioAuthenticationOptions> options,
        IPortfolioTokenService tokenService)
    {
        _options = options.Value;
        _tokenService = tokenService;
    }

    public Task<LoginResultDto> LoginAsync(LoginRequestDto input, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.SigningKey) ||
            string.IsNullOrWhiteSpace(_options.AdminUserName) ||
            string.IsNullOrWhiteSpace(_options.AdminPassword))
        {
            throw new PortfolioBusinessException(
                PortfolioErrorCodes.AuthenticationNotConfigured,
                "Errors.Auth.NotConfigured");
        }

        if (!string.Equals(input.UserName, _options.AdminUserName, StringComparison.Ordinal) ||
            !string.Equals(input.Password, _options.AdminPassword, StringComparison.Ordinal))
        {
            throw new PortfolioBusinessException(
                PortfolioErrorCodes.InvalidCredentials,
                "Errors.Auth.InvalidCredentials");
        }

        var permissions = new[]
        {
            PortfolioPermissions.Identity.Read,
            PortfolioPermissions.Identity.Manage,
            PortfolioPermissions.AppShell.Read,
            PortfolioPermissions.AppShell.Manage
        };
        var expiresAtUtc = DateTimeOffset.UtcNow.AddMinutes(Math.Max(5, _options.AccessTokenMinutes));
        var token = _tokenService.CreateToken("portfolio-admin", input.UserName, permissions, expiresAtUtc);

        return Task.FromResult(new LoginResultDto(token, "Bearer", expiresAtUtc, permissions));
    }
}
