namespace KareemPortfolio.Application.Contracts.AppShell;

public interface IAppShellAppService
{
    Task<AppShellDto> GetAsync(string? culture, string? theme, CancellationToken cancellationToken = default);

    Task<AppShellDto> UpdateAsync(
        UpdateAppShellDto input,
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default);
}
