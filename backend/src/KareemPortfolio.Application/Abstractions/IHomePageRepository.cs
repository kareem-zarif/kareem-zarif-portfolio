using KareemPortfolio.Domain.HomePage;

namespace KareemPortfolio.Application.Abstractions;

public interface IHomePageRepository
{
    Task<HomePageContent> GetAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(HomePageContent content, CancellationToken cancellationToken = default);
}
