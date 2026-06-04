using KareemPortfolio.Application.Contracts.PortfolioIdentity;

namespace KareemPortfolio.Application.Contracts.AppShell;

public sealed record UpdateAppShellDto(
    LocalizedTextDto BrandName,
    string BrandInitials,
    LocalizedTextDto Tagline,
    string DefaultCulture,
    IReadOnlyList<string> SupportedCultures,
    string DefaultTheme,
    IReadOnlyList<string> SupportedThemes,
    IReadOnlyList<UpdateNavigationItemDto> Navigation,
    IReadOnlyList<UpdateFooterLinkDto> FooterLinks,
    IReadOnlyList<UpdateRouteDefinitionDto> Routes,
    UpdateNotFoundContentDto NotFound);

public sealed record UpdateNavigationItemDto(
    string Key,
    LocalizedTextDto Label,
    string Route,
    string Icon,
    int DisplayOrder,
    string Layout,
    bool RequiresAuth,
    bool IsExternal,
    bool OpenInNewTab,
    bool ExactMatch);

public sealed record UpdateFooterLinkDto(
    string Key,
    LocalizedTextDto Label,
    string Url,
    string Icon,
    string Group,
    int DisplayOrder,
    bool IsExternal,
    bool OpenInNewTab);

public sealed record UpdateRouteDefinitionDto(
    string Path,
    string Layout,
    LocalizedTextDto Title,
    bool RequiresAuth,
    bool IsDynamic,
    int DisplayOrder);

public sealed record UpdateNotFoundContentDto(
    LocalizedTextDto Title,
    LocalizedTextDto Description,
    LocalizedTextDto HomeCtaLabel,
    string HomeRoute);
