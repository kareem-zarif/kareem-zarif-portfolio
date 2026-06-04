using KareemPortfolio.Application.Contracts.Permissions;
using KareemPortfolio.Application.Contracts.PortfolioIdentity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareemPortfolio.HttpApi.Controllers;

[ApiController]
[Route("api/portfolio/identity")]
public sealed class PortfolioIdentityController : ControllerBase
{
    private readonly IPortfolioIdentityAppService _identityAppService;

    public PortfolioIdentityController(IPortfolioIdentityAppService identityAppService)
    {
        _identityAppService = identityAppService;
    }

    [HttpGet]
    [AllowAnonymous]
    public Task<PortfolioIdentityDto> GetAsync(
        [FromQuery] string? culture,
        [FromQuery] string? theme,
        CancellationToken cancellationToken)
    {
        return _identityAppService.GetAsync(culture, theme, cancellationToken);
    }

    [HttpPut]
    [Authorize(Policy = PortfolioPermissions.Identity.Manage)]
    public Task<PortfolioIdentityDto> UpdateAsync(
        [FromBody] UpdatePortfolioIdentityDto input,
        [FromQuery] string? culture,
        [FromQuery] string? theme,
        CancellationToken cancellationToken)
    {
        return _identityAppService.UpdateAsync(input, culture, theme, cancellationToken);
    }
}
