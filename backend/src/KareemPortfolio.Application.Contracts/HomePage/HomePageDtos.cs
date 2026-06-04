using KareemPortfolio.Application.Contracts.PortfolioIdentity;

namespace KareemPortfolio.Application.Contracts.HomePage;

/// <summary>
/// Frontend-ready home-page contract for Story 2.1. Every localized string is
/// already resolved for the requested <see cref="Culture"/> (with
/// <see cref="Direction"/> set to ltr/rtl), the design profile carries the
/// theme tokens, breakpoints, and motion guidance for the Angular site, and
/// <see cref="Translations"/> exposes the raw English/Arabic values for the
/// admin editor.
/// </summary>
public sealed record HomePageDto(
    string Culture,
    string Direction,
    HomeHeroSectionDto Hero,
    IReadOnlyList<TechStackCardDto> TechStack,
    IReadOnlyList<FeaturedProjectDto> FeaturedProjects,
    ErpHighlightDto ErpHighlight,
    IReadOnlyList<BusinessValuePillarDto> BusinessValue,
    ContactCallToActionDto ContactCallToAction,
    PortfolioDesignProfileDto Design,
    HomePageTranslationsDto Translations);

public sealed record HomeHeroSectionDto(
    string Eyebrow,
    string Headline,
    string Subheadline,
    IReadOnlyList<HeroCallToActionDto> Actions,
    IReadOnlyList<HomeHeroStatDto> Stats,
    bool IsVisible);

public sealed record HomeHeroStatDto(
    string Key,
    string Value,
    string Label,
    int DisplayOrder);

public sealed record TechStackCardDto(
    string Key,
    string Name,
    string Category,
    string Description,
    string Icon,
    int DisplayOrder,
    bool IsPrimary);

public sealed record FeaturedProjectDto(
    string Key,
    string Slug,
    string Title,
    string Summary,
    string BusinessValue,
    string ProjectType,
    IReadOnlyList<string> TechStack,
    string GithubUrl,
    string LiveDemoUrl,
    string CaseStudyUrl,
    int DisplayOrder,
    bool IsErp);

public sealed record ErpHighlightDto(
    string Title,
    string Description,
    IReadOnlyList<ErpHighlightCardDto> Cards,
    string ProjectSlug,
    string CaseStudyUrl,
    bool IsVisible);

public sealed record ErpHighlightCardDto(
    string Key,
    string Title,
    string Description,
    string Icon,
    int DisplayOrder);

public sealed record BusinessValuePillarDto(
    string Key,
    string Title,
    string Description,
    string Icon,
    int DisplayOrder);

public sealed record ContactCallToActionDto(
    string Title,
    string Description,
    string PrimaryLabel,
    string PrimaryUrl,
    string SecondaryLabel,
    string SecondaryUrl,
    bool IsVisible);

/// <summary>
/// Raw bilingual values for the admin editor, mirroring the resolved sections.
/// </summary>
public sealed record HomePageTranslationsDto(
    HomeHeroTranslationsDto Hero,
    IReadOnlyList<TechStackCardTranslationsDto> TechStack,
    IReadOnlyList<FeaturedProjectTranslationsDto> FeaturedProjects,
    ErpHighlightTranslationsDto ErpHighlight,
    IReadOnlyList<BusinessValuePillarTranslationsDto> BusinessValue,
    ContactCallToActionTranslationsDto ContactCallToAction);

public sealed record HomeHeroTranslationsDto(
    LocalizedTextDto Eyebrow,
    LocalizedTextDto Headline,
    LocalizedTextDto Subheadline);

public sealed record TechStackCardTranslationsDto(
    string Key,
    LocalizedTextDto Name,
    LocalizedTextDto Category,
    LocalizedTextDto Description);

public sealed record FeaturedProjectTranslationsDto(
    string Key,
    LocalizedTextDto Title,
    LocalizedTextDto Summary,
    LocalizedTextDto BusinessValue);

public sealed record ErpHighlightTranslationsDto(
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    IReadOnlyList<ErpHighlightCardTranslationsDto> Cards);

public sealed record ErpHighlightCardTranslationsDto(
    string Key,
    LocalizedTextDto Title,
    LocalizedTextDto Description);

public sealed record BusinessValuePillarTranslationsDto(
    string Key,
    LocalizedTextDto Title,
    LocalizedTextDto Description);

public sealed record ContactCallToActionTranslationsDto(
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    LocalizedTextDto PrimaryLabel,
    LocalizedTextDto SecondaryLabel);
