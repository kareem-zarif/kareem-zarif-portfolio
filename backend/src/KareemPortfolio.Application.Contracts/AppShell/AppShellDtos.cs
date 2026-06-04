using KareemPortfolio.Application.Contracts.PortfolioIdentity;

namespace KareemPortfolio.Application.Contracts.AppShell;

/// <summary>
/// Frontend-ready app-shell contract for Story 1.2. All localized text is
/// already resolved for the requested <see cref="Culture"/>, while the raw
/// English/Arabic values remain available through <see cref="Translations"/>
/// for the admin editor.
/// </summary>
public sealed record AppShellDto(
    string Culture,
    string Direction,
    string BrandName,
    string BrandInitials,
    string Tagline,
    AppShellLocalizationDto Localization,
    AppShellThemeDto Theme,
    IReadOnlyList<NavigationItemDto> PublicNavigation,
    IReadOnlyList<NavigationItemDto> AdminNavigation,
    IReadOnlyList<FooterGroupDto> Footer,
    IReadOnlyList<RouteDefinitionDto> Routes,
    NotFoundContentDto NotFound,
    PortfolioDesignProfileDto Design,
    AppShellTranslationsDto Translations);

public sealed record AppShellLocalizationDto(
    string DefaultCulture,
    string ActiveCulture,
    string Direction,
    IReadOnlyList<SupportedCultureDto> SupportedCultures);

public sealed record SupportedCultureDto(
    string Code,
    string NativeName,
    string EnglishName,
    string Direction,
    bool IsDefault,
    bool IsActive);

public sealed record AppShellThemeDto(
    string DefaultTheme,
    string ActiveTheme,
    IReadOnlyList<string> SupportedThemes);

public sealed record NavigationItemDto(
    string Key,
    string Label,
    string Route,
    string Icon,
    int DisplayOrder,
    string Layout,
    bool RequiresAuth,
    bool IsExternal,
    bool OpenInNewTab,
    bool ExactMatch);

public sealed record FooterGroupDto(
    string Group,
    IReadOnlyList<FooterLinkDto> Items);

public sealed record FooterLinkDto(
    string Key,
    string Label,
    string Url,
    string Icon,
    string Group,
    int DisplayOrder,
    bool IsExternal,
    bool OpenInNewTab);

public sealed record RouteDefinitionDto(
    string Path,
    string Layout,
    string Title,
    bool RequiresAuth,
    bool IsDynamic,
    int DisplayOrder);

public sealed record NotFoundContentDto(
    string Title,
    string Description,
    string HomeCtaLabel,
    string HomeRoute);

public sealed record AppShellTranslationsDto(
    LocalizedTextDto BrandName,
    LocalizedTextDto Tagline,
    NotFoundTranslationsDto NotFound);

public sealed record NotFoundTranslationsDto(
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    LocalizedTextDto HomeCtaLabel);
