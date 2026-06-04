using KareemPortfolio.Application.Contracts.PortfolioIdentity;

namespace KareemPortfolio.Application.Contracts.HomePage;

/// <summary>
/// Admin payload that fully replaces the home-page content. All localized
/// fields carry both English and Arabic so the public site stays bilingual.
/// </summary>
public sealed record UpdateHomePageDto(
    UpdateHomeHeroSectionDto Hero,
    IReadOnlyList<UpdateTechStackCardDto> TechStack,
    IReadOnlyList<UpdateFeaturedProjectDto> FeaturedProjects,
    UpdateErpHighlightDto ErpHighlight,
    IReadOnlyList<UpdateBusinessValuePillarDto> BusinessValue,
    UpdateContactCallToActionDto ContactCallToAction);

public sealed record UpdateHomeHeroSectionDto(
    LocalizedTextDto Eyebrow,
    LocalizedTextDto Headline,
    LocalizedTextDto Subheadline,
    IReadOnlyList<UpdateHeroCallToActionDto> Actions,
    IReadOnlyList<UpdateHomeHeroStatDto> Stats,
    bool IsVisible);

public sealed record UpdateHomeHeroStatDto(
    string Key,
    string Value,
    LocalizedTextDto Label,
    int DisplayOrder);

public sealed record UpdateTechStackCardDto(
    string Key,
    LocalizedTextDto Name,
    LocalizedTextDto Category,
    LocalizedTextDto Description,
    string Icon,
    int DisplayOrder,
    bool IsPrimary);

public sealed record UpdateFeaturedProjectDto(
    string Key,
    string Slug,
    LocalizedTextDto Title,
    LocalizedTextDto Summary,
    LocalizedTextDto BusinessValue,
    string ProjectType,
    IReadOnlyList<string> TechStack,
    string GithubUrl,
    string LiveDemoUrl,
    string CaseStudyUrl,
    int DisplayOrder,
    bool IsErp);

public sealed record UpdateErpHighlightDto(
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    IReadOnlyList<UpdateErpHighlightCardDto> Cards,
    string ProjectSlug,
    string CaseStudyUrl,
    bool IsVisible);

public sealed record UpdateErpHighlightCardDto(
    string Key,
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    string Icon,
    int DisplayOrder);

public sealed record UpdateBusinessValuePillarDto(
    string Key,
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    string Icon,
    int DisplayOrder);

public sealed record UpdateContactCallToActionDto(
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    LocalizedTextDto PrimaryLabel,
    string PrimaryUrl,
    LocalizedTextDto SecondaryLabel,
    string SecondaryUrl,
    bool IsVisible);
