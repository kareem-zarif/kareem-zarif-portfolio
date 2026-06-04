using KareemPortfolio.Application.AppShell;
using KareemPortfolio.Application.Authentication;
using KareemPortfolio.Application.Contracts.AppShell;
using KareemPortfolio.Application.Contracts.Authentication;
using KareemPortfolio.Application.Contracts.HomePage;
using KareemPortfolio.Application.Contracts.PortfolioIdentity;
using KareemPortfolio.Application.HomePage;
using KareemPortfolio.Application.PortfolioIdentity;
using Microsoft.Extensions.DependencyInjection;

namespace KareemPortfolio.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPortfolioApplication(this IServiceCollection services)
    {
        services.AddScoped<IPortfolioIdentityAppService, PortfolioIdentityAppService>();
        services.AddScoped<IAppShellAppService, AppShellAppService>();
        services.AddScoped<IHomePageAppService, HomePageAppService>();
        services.AddScoped<IAuthenticationAppService, AuthenticationAppService>();

        return services;
    }
}
