namespace KareemPortfolio.Application.Contracts.HomePage;

public interface IHomePageAppService
{
    Task<HomePageDto> GetAsync(string? culture, string? theme, CancellationToken cancellationToken = default);

    Task<HomePageDto> UpdateAsync(
        UpdateHomePageDto input,
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default);
}
