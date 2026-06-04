using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Infrastructure.Authentication;
using KareemPortfolio.Infrastructure.PortfolioIdentity;
using Microsoft.Extensions.DependencyInjection;

namespace KareemPortfolio.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPortfolioInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPortfolioIdentityRepository, JsonPortfolioIdentityRepository>();
        services.AddSingleton<IPortfolioTokenService, HmacJwtTokenService>();

        return services;
    }
}
