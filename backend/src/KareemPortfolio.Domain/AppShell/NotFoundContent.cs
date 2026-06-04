using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.AppShell;

public sealed record NotFoundContent
{
    public NotFoundContent(
        LocalizedText title,
        LocalizedText description,
        LocalizedText homeCtaLabel,
        string homeRoute)
    {
        Title = title;
        Description = description;
        HomeCtaLabel = homeCtaLabel;
        HomeRoute = (homeRoute ?? string.Empty).Trim();
    }

    public LocalizedText Title { get; init; }

    public LocalizedText Description { get; init; }

    public LocalizedText HomeCtaLabel { get; init; }

    public string HomeRoute { get; init; }

    public void Validate(ICollection<PortfolioValidationError> errors)
    {
        Title.Validate("notFound.title", errors, 120);
        Description.Validate("notFound.description", errors, 400);
        HomeCtaLabel.Validate("notFound.homeCtaLabel", errors, 80);

        if (string.IsNullOrWhiteSpace(HomeRoute))
        {
            errors.Add(new PortfolioValidationError("notFound.homeRoute", "Errors.AppShell.RoutePathRequired"));
        }
    }
}
