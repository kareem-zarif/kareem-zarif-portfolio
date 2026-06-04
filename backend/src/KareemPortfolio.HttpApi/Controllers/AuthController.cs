using KareemPortfolio.Application.Contracts.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareemPortfolio.HttpApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthenticationAppService _authenticationAppService;

    public AuthController(IAuthenticationAppService authenticationAppService)
    {
        _authenticationAppService = authenticationAppService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<LoginResultDto> LoginAsync(
        [FromBody] LoginRequestDto input,
        CancellationToken cancellationToken)
    {
        return _authenticationAppService.LoginAsync(input, cancellationToken);
    }
}
