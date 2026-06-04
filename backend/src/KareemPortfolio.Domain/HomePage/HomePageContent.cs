using KareemPortfolio.Domain.Errors;
using KareemPortfolio.Domain.Exceptions;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// Aggregate root for Story 2.1 - Home Page. Owns the six home-page sections
/// the Angular public site renders: hero, tech-stack quick cards, featured
/// projects, the ERP experience highlight, business-value pillars, and the
/// closing contact call-to-action. All content is bilingual (English/Arabic)
/// and order-controlled so the public site can render and translate it
/// directly while the admin editor manages the raw values.
/// </summary>
public sealed class HomePageContent
{
    public HomePageContent(
        HomeHeroSection hero,
        IReadOnlyList<TechStackCard> techStack,
        IReadOnlyList<FeaturedProject> featuredProjects,
        ErpHighlight erpHighlight,
        IReadOnlyList<BusinessValuePillar> businessValue,
        ContactCallToActionSection contactCallToAction)
    {
        Apply(hero, techStack, featuredProjects, erpHighlight, businessValue, contactCallToAction);
    }

    public HomeHeroSection Hero { get; private set; } = null!;

    public IReadOnlyList<TechStackCard> TechStack { get; private set; } = null!;

    public IReadOnlyList<FeaturedProject> FeaturedProjects { get; private set; } = null!;

    public ErpHighlight ErpHighlight { get; private set; } = null!;

    public IReadOnlyList<BusinessValuePillar> BusinessValue { get; private set; } = null!;

    public ContactCallToActionSection ContactCallToAction { get; private set; } = null!;

    public void Update(
        HomeHeroSection hero,
        IReadOnlyList<TechStackCard> techStack,
        IReadOnlyList<FeaturedProject> featuredProjects,
        ErpHighlight erpHighlight,
        IReadOnlyList<BusinessValuePillar> businessValue,
        ContactCallToActionSection contactCallToAction)
    {
        Apply(hero, techStack, featuredProjects, erpHighlight, businessValue, contactCallToAction);
    }

    private void Apply(
        HomeHeroSection hero,
        IReadOnlyList<TechStackCard> techStack,
        IReadOnlyList<FeaturedProject> featuredProjects,
        ErpHighlight erpHighlight,
        IReadOnlyList<BusinessValuePillar> businessValue,
        ContactCallToActionSection contactCallToAction)
    {
        Hero = hero;
        TechStack = techStack.OrderBy(card => card.DisplayOrder).ToArray();
        FeaturedProjects = featuredProjects.OrderBy(project => project.DisplayOrder).ToArray();
        ErpHighlight = erpHighlight;
        BusinessValue = businessValue.OrderBy(pillar => pillar.DisplayOrder).ToArray();
        ContactCallToAction = contactCallToAction;

        Validate();
    }

    private void Validate()
    {
        var errors = new List<PortfolioValidationError>();

        Hero.Validate(errors);

        if (TechStack.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(TechStack), "Errors.Home.TechStackRequired"));
        }

        if (FeaturedProjects.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(FeaturedProjects), "Errors.Home.FeaturedProjectsRequired"));
        }
        else if (!FeaturedProjects.Any(project => project.IsErp))
        {
            // Story 2.1 / 3.3 acceptance: the featured ERP project must appear on the home page.
            errors.Add(new PortfolioValidationError(nameof(FeaturedProjects), "Errors.Home.FeaturedErpRequired"));
        }

        if (BusinessValue.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(BusinessValue), "Errors.Home.BusinessValueRequired"));
        }

        for (var index = 0; index < TechStack.Count; index++)
        {
            TechStack[index].Validate(index, errors);
        }

        for (var index = 0; index < FeaturedProjects.Count; index++)
        {
            FeaturedProjects[index].Validate(index, errors);
        }

        ErpHighlight.Validate(errors);

        for (var index = 0; index < BusinessValue.Count; index++)
        {
            BusinessValue[index].Validate(index, errors);
        }

        ContactCallToAction.Validate(errors);

        if (errors.Count > 0)
        {
            throw new PortfolioValidationException(PortfolioErrorCodes.HomePageValidationFailed, errors);
        }
    }
}
