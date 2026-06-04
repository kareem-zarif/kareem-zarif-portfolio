namespace KareemPortfolio.Application.Contracts.PortfolioIdentity;

public interface IPortfolioIdentityAppService
{
    Task<PortfolioIdentityDto> GetAsync(string? culture, string? theme, CancellationToken cancellationToken = default);

    Task<PortfolioIdentityDto> UpdateAsync(
        UpdatePortfolioIdentityDto input,
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default);
}
