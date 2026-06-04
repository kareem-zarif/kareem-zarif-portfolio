using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.HomePage;
using KareemPortfolio.Application.Contracts.PortfolioIdentity;
using KareemPortfolio.Domain.HomePage;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Application.HomePage;

public sealed class HomePageAppService : IHomePageAppService
{
    private static readonly string[] SupportedThemes = ["dark", "light"];

    private readonly IHomePageRepository _repository;
    private readonly IPortfolioStringLocalizer _localizer;

    public HomePageAppService(IHomePageRepository repository, IPortfolioStringLocalizer localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<HomePageDto> GetAsync(
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default)
    {
        var content = await _repository.GetAsync(cancellationToken);
        return Map(content, culture, theme);
    }

    public async Task<HomePageDto> UpdateAsync(
        UpdateHomePageDto input,
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default)
    {
        var content = await _repository.GetAsync(cancellationToken);

        content.Update(
            ToDomain(input.Hero),
            input.TechStack.Select(ToDomain).ToArray(),
            input.FeaturedProjects.Select(ToDomain).ToArray(),
            ToDomain(input.ErpHighlight),
            input.BusinessValue.Select(ToDomain).ToArray(),
            ToDomain(input.ContactCallToAction));

        await _repository.SaveAsync(content, cancellationToken);

        return Map(content, culture, theme);
    }

    private HomePageDto Map(HomePageContent content, string? culture, string? theme)
    {
        var activeCulture = _localizer.NormalizeCulture(culture);
        var direction = _localizer.ResolveDirection(activeCulture);
        var activeTheme = NormalizeTheme(theme);

        return new HomePageDto(
            activeCulture,
            direction,
            MapHero(content.Hero, activeCulture),
            content.TechStack
                .Select(card => new TechStackCardDto(
                    card.Key,
                    card.Name.Resolve(activeCulture),
                    card.Category.Resolve(activeCulture),
                    card.Description.Resolve(activeCulture),
                    card.Icon,
                    card.DisplayOrder,
                    card.IsPrimary))
                .ToArray(),
            content.FeaturedProjects
                .Select(project => new FeaturedProjectDto(
                    project.Key,
                    project.Slug,
                    project.Title.Resolve(activeCulture),
                    project.Summary.Resolve(activeCulture),
                    project.BusinessValue.Resolve(activeCulture),
                    project.ProjectType,
                    project.TechStack,
                    project.GithubUrl,
                    project.LiveDemoUrl,
                    project.CaseStudyUrl,
                    project.DisplayOrder,
                    project.IsErp))
                .ToArray(),
            MapErpHighlight(content.ErpHighlight, activeCulture),
            content.BusinessValue
                .Select(pillar => new BusinessValuePillarDto(
                    pillar.Key,
                    pillar.Title.Resolve(activeCulture),
                    pillar.Description.Resolve(activeCulture),
                    pillar.Icon,
                    pillar.DisplayOrder))
                .ToArray(),
            MapContact(content.ContactCallToAction, activeCulture),
            BuildDesignProfile(activeTheme),
            BuildTranslations(content));
    }

    private static HomeHeroSectionDto MapHero(HomeHeroSection hero, string activeCulture)
    {
        return new HomeHeroSectionDto(
            hero.Eyebrow.Resolve(activeCulture),
            hero.Headline.Resolve(activeCulture),
            hero.Subheadline.Resolve(activeCulture),
            hero.Actions
                .Select(action => new HeroCallToActionDto(
                    action.Key,
                    action.Label.Resolve(activeCulture),
                    action.Url,
                    action.DisplayOrder,
                    action.IsPrimary,
                    action.OpenInNewTab))
                .ToArray(),
            hero.Stats
                .Select(stat => new HomeHeroStatDto(
                    stat.Key,
                    stat.Value,
                    stat.Label.Resolve(activeCulture),
                    stat.DisplayOrder))
                .ToArray(),
            hero.IsVisible);
    }

    private static ErpHighlightDto MapErpHighlight(ErpHighlight highlight, string activeCulture)
    {
        return new ErpHighlightDto(
            highlight.Title.Resolve(activeCulture),
            highlight.Description.Resolve(activeCulture),
            highlight.Cards
                .Select(card => new ErpHighlightCardDto(
                    card.Key,
                    card.Title.Resolve(activeCulture),
                    card.Description.Resolve(activeCulture),
                    card.Icon,
                    card.DisplayOrder))
                .ToArray(),
            highlight.ProjectSlug,
            highlight.CaseStudyUrl,
            highlight.IsVisible);
    }

    private static ContactCallToActionDto MapContact(ContactCallToActionSection contact, string activeCulture)
    {
        return new ContactCallToActionDto(
            contact.Title.Resolve(activeCulture),
            contact.Description.Resolve(activeCulture),
            contact.PrimaryLabel.Resolve(activeCulture),
            contact.PrimaryUrl,
            contact.SecondaryLabel.Resolve(activeCulture),
            contact.SecondaryUrl,
            contact.IsVisible);
    }

    private static HomePageTranslationsDto BuildTranslations(HomePageContent content)
    {
        return new HomePageTranslationsDto(
            new HomeHeroTranslationsDto(
                ToDto(content.Hero.Eyebrow),
                ToDto(content.Hero.Headline),
                ToDto(content.Hero.Subheadline)),
            content.TechStack
                .Select(card => new TechStackCardTranslationsDto(
                    card.Key,
                    ToDto(card.Name),
                    ToDto(card.Category),
                    ToDto(card.Description)))
                .ToArray(),
            content.FeaturedProjects
                .Select(project => new FeaturedProjectTranslationsDto(
                    project.Key,
                    ToDto(project.Title),
                    ToDto(project.Summary),
                    ToDto(project.BusinessValue)))
                .ToArray(),
            new ErpHighlightTranslationsDto(
                ToDto(content.ErpHighlight.Title),
                ToDto(content.ErpHighlight.Description),
                content.ErpHighlight.Cards
                    .Select(card => new ErpHighlightCardTranslationsDto(
                        card.Key,
                        ToDto(card.Title),
                        ToDto(card.Description)))
                    .ToArray()),
            content.BusinessValue
                .Select(pillar => new BusinessValuePillarTranslationsDto(
                    pillar.Key,
                    ToDto(pillar.Title),
                    ToDto(pillar.Description)))
                .ToArray(),
            new ContactCallToActionTranslationsDto(
                ToDto(content.ContactCallToAction.Title),
                ToDto(content.ContactCallToAction.Description),
                ToDto(content.ContactCallToAction.PrimaryLabel),
                ToDto(content.ContactCallToAction.SecondaryLabel)));
    }

    private static PortfolioDesignProfileDto BuildDesignProfile(string activeTheme)
    {
        return new PortfolioDesignProfileDto(
            "Modern, simple SaaS/ERP product home page with a confident hero, scannable quick cards, a featured ERP case study, and a strong contact call-to-action.",
            activeTheme,
            SupportedThemes,
            [
                new ThemeTokenDto(
                    "dark",
                    "#0B1220",
                    "#111827",
                    "#F8FAFC",
                    "#CBD5E1",
                    "#38BDF8",
                    "#22C55E",
                    "#243244"),
                new ThemeTokenDto(
                    "light",
                    "#F8FAFC",
                    "#FFFFFF",
                    "#0F172A",
                    "#475569",
                    "#0369A1",
                    "#15803D",
                    "#D7DEE8")
            ],
            [
                new ResponsiveBreakpointDto("mobile", 0, "Phones and narrow screens"),
                new ResponsiveBreakpointDto("tablet", 768, "Tablets and small laptops"),
                new ResponsiveBreakpointDto("laptop", 1024, "Laptop screens"),
                new ResponsiveBreakpointDto("desktop", 1280, "Standard desktop screens")
            ],
            new MotionProfileDto(
                "subtle",
                180,
                "ease-out",
                ["hero text reveal", "stat count-up", "section entrance on scroll", "card hover lift", "theme toggle"]),
            new AccessibilityProfileDto(
                "en",
                "ar",
                SupportsRtl: true,
                SupportsLtr: true,
                RespectsReducedMotion: true));
    }

    private static string NormalizeTheme(string? theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
        {
            return "dark";
        }

        var normalizedTheme = theme.Trim().ToLowerInvariant();
        return SupportedThemes.Contains(normalizedTheme) ? normalizedTheme : "dark";
    }

    private static HomeHeroSection ToDomain(UpdateHomeHeroSectionDto input)
    {
        return new HomeHeroSection(
            ToDomain(input.Eyebrow),
            ToDomain(input.Headline),
            ToDomain(input.Subheadline),
            input.Actions.Select(ToDomain).ToArray(),
            input.Stats.Select(ToDomain).ToArray(),
            input.IsVisible);
    }

    private static HomeHeroStat ToDomain(UpdateHomeHeroStatDto input)
    {
        return new HomeHeroStat(input.Key, input.Value, ToDomain(input.Label), input.DisplayOrder);
    }

    private static HeroCallToAction ToDomain(UpdateHeroCallToActionDto input)
    {
        return new HeroCallToAction(
            input.Key,
            ToDomain(input.Label),
            input.Url,
            input.DisplayOrder,
            input.IsPrimary,
            input.OpenInNewTab);
    }

    private static TechStackCard ToDomain(UpdateTechStackCardDto input)
    {
        return new TechStackCard(
            input.Key,
            ToDomain(input.Name),
            ToDomain(input.Category),
            ToDomain(input.Description),
            input.Icon,
            input.DisplayOrder,
            input.IsPrimary);
    }

    private static FeaturedProject ToDomain(UpdateFeaturedProjectDto input)
    {
        return new FeaturedProject(
            input.Key,
            input.Slug,
            ToDomain(input.Title),
            ToDomain(input.Summary),
            ToDomain(input.BusinessValue),
            input.ProjectType,
            input.TechStack,
            input.GithubUrl,
            input.LiveDemoUrl,
            input.CaseStudyUrl,
            input.DisplayOrder,
            input.IsErp);
    }

    private static ErpHighlight ToDomain(UpdateErpHighlightDto input)
    {
        return new ErpHighlight(
            ToDomain(input.Title),
            ToDomain(input.Description),
            input.Cards.Select(ToDomain).ToArray(),
            input.ProjectSlug,
            input.CaseStudyUrl,
            input.IsVisible);
    }

    private static ErpHighlightCard ToDomain(UpdateErpHighlightCardDto input)
    {
        return new ErpHighlightCard(
            input.Key,
            ToDomain(input.Title),
            ToDomain(input.Description),
            input.Icon,
            input.DisplayOrder);
    }

    private static BusinessValuePillar ToDomain(UpdateBusinessValuePillarDto input)
    {
        return new BusinessValuePillar(
            input.Key,
            ToDomain(input.Title),
            ToDomain(input.Description),
            input.Icon,
            input.DisplayOrder);
    }

    private static ContactCallToActionSection ToDomain(UpdateContactCallToActionDto input)
    {
        return new ContactCallToActionSection(
            ToDomain(input.Title),
            ToDomain(input.Description),
            ToDomain(input.PrimaryLabel),
            input.PrimaryUrl,
            ToDomain(input.SecondaryLabel),
            input.SecondaryUrl,
            input.IsVisible);
    }

    private static LocalizedText ToDomain(LocalizedTextDto input)
    {
        return new LocalizedText(input.En, input.Ar);
    }

    private static LocalizedTextDto ToDto(LocalizedText value)
    {
        return new LocalizedTextDto(value.En, value.Ar);
    }
}
