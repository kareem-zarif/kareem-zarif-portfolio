using KareemPortfolio.Domain.AppShell;

namespace KareemPortfolio.Application.Abstractions;

public interface IAppShellRepository
{
    Task<AppShellConfiguration> GetAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(AppShellConfiguration configuration, CancellationToken cancellationToken = default);
}
