using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Infrastructure.AppShell;
using KareemPortfolio.Infrastructure.Authentication;
using KareemPortfolio.Infrastructure.HomePage;
using KareemPortfolio.Infrastructure.PortfolioIdentity;
using Microsoft.Extensions.DependencyInjection;

namespace KareemPortfolio.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPortfolioInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPortfolioIdentityRepository, JsonPortfolioIdentityRepository>();
        services.AddSingleton<IAppShellRepository, JsonAppShellRepository>();
        services.AddSingleton<IHomePageRepository, JsonHomePageRepository>();
        services.AddSingleton<IPortfolioTokenService, HmacJwtTokenService>();

        return services;
    }
}
