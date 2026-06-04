namespace KareemPortfolio.Application.Contracts.Authentication;

public interface IAuthenticationAppService
{
    Task<LoginResultDto> LoginAsync(LoginRequestDto input, CancellationToken cancellationToken = default);
}
