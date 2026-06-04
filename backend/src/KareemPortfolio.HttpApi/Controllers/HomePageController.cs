using KareemPortfolio.Application.Contracts.HomePage;
using KareemPortfolio.Application.Contracts.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareemPortfolio.HttpApi.Controllers;

[ApiController]
[Route("api/portfolio/home-page")]
public sealed class HomePageController : ControllerBase
{
    private readonly IHomePageAppService _homePageAppService;

    public HomePageController(IHomePageAppService homePageAppService)
    {
        _homePageAppService = homePageAppService;
    }

    [HttpGet]
    [AllowAnonymous]
    public Task<HomePageDto> GetAsync(
        [FromQuery] string? culture,
        [FromQuery] string? theme,
        CancellationToken cancellationToken)
    {
        return _homePageAppService.GetAsync(culture, theme, cancellationToken);
    }

    [HttpPut]
    [Authorize(Policy = PortfolioPermissions.HomePage.Manage)]
    public Task<HomePageDto> UpdateAsync(
        [FromBody] UpdateHomePageDto input,
        [FromQuery] string? culture,
        [FromQuery] string? theme,
        CancellationToken cancellationToken)
    {
        return _homePageAppService.UpdateAsync(input, culture, theme, cancellationToken);
    }
}
