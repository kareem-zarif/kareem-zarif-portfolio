using KareemPortfolio.Application.Contracts.AppShell;
using KareemPortfolio.Application.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareemPortfolio.HttpApi.Controllers;

[ApiController]
[Route("api/portfolio/app-shell")]
public sealed class AppShellController : ControllerBase
{
    private readonly IAppShellAppService _appShellAppService;

    public AppShellController(IAppShellAppService appShellAppService)
    {
        _appShellAppService = appShellAppService;
    }

    [HttpGet]
    [AllowAnonymous]
    public Task<AppShellDto> GetAsync(
        [FromQuery] string? culture,
        [FromQuery] string? theme,
        CancellationToken cancellationToken)
    {
        return _appShellAppService.GetAsync(culture, theme, cancellationToken);
    }

    [HttpPut]
    [Authorize(Policy = PortfolioPermissions.AppShell.Manage)]
    public Task<AppShellDto> UpdateAsync(
        [FromBody] UpdateAppShellDto input,
        [FromQuery] string? culture,
        [FromQuery] string? theme,
        CancellationToken cancellationToken)
    {
        return _appShellAppService.UpdateAsync(input, culture, theme, cancellationToken);
    }
}
