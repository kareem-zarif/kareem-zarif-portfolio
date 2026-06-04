using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Application.Abstractions;

public interface IPortfolioIdentityRepository
{
    Task<PortfolioIdentityProfile> GetAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(PortfolioIdentityProfile identity, CancellationToken cancellationToken = default);
}
