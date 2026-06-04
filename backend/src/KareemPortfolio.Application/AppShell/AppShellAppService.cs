using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.AppShell;
using KareemPortfolio.Application.Contracts.PortfolioIdentity;
using KareemPortfolio.Domain.AppShell;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Application.AppShell;

public sealed class AppShellAppService : IAppShellAppService
{
    private static readonly string[] SupportedThemes = ["dark", "light"];

    private static readonly IReadOnlyDictionary<string, (string Native, string English)> CultureNames =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["en"] = ("English", "English"),
            ["ar"] = ("العربية", "Arabic")
        };

    private readonly IAppShellRepository _repository;
    private readonly IPortfolioStringLocalizer _localizer;

    public AppShellAppService(IAppShellRepository repository, IPortfolioStringLocalizer localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<AppShellDto> GetAsync(
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default)
    {
        var configuration = await _repository.GetAsync(cancellationToken);
        return Map(configuration, culture, theme);
    }

    public async Task<AppShellDto> UpdateAsync(
        UpdateAppShellDto input,
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default)
    {
        var configuration = await _repository.GetAsync(cancellationToken);

        configuration.Update(
            ToDomain(input.BrandName),
            input.BrandInitials,
            ToDomain(input.Tagline),
            input.DefaultCulture,
            input.SupportedCultures,
            input.DefaultTheme,
            input.SupportedThemes,
            input.Navigation.Select(ToDomain).ToArray(),
            input.FooterLinks.Select(ToDomain).ToArray(),
            input.Routes.Select(ToDomain).ToArray(),
            ToDomain(input.NotFound));

        await _repository.SaveAsync(configuration, cancellationToken);

        return Map(configuration, culture, theme);
    }

    private AppShellDto Map(AppShellConfiguration configuration, string? culture, string? theme)
    {
        var activeCulture = _localizer.NormalizeCulture(culture);
        var direction = _localizer.ResolveDirection(activeCulture);
        var activeTheme = NormalizeTheme(theme, configuration.DefaultTheme);

        return new AppShellDto(
            activeCulture,
            direction,
            configuration.BrandName.Resolve(activeCulture),
            configuration.BrandInitials,
            configuration.Tagline.Resolve(activeCulture),
            BuildLocalization(configuration, activeCulture),
            new AppShellThemeDto(configuration.DefaultTheme, activeTheme, configuration.SupportedThemes),
            MapNavigation(configuration, LayoutAreas.Public, activeCulture),
            MapNavigation(configuration, LayoutAreas.Admin, activeCulture),
            MapFooter(configuration, activeCulture),
            configuration.Routes
                .Select(route => new RouteDefinitionDto(
                    route.Path,
                    route.Layout,
                    route.Title.Resolve(activeCulture),
                    route.RequiresAuth,
                    route.IsDynamic,
                    route.DisplayOrder))
                .ToArray(),
            new NotFoundContentDto(
                configuration.NotFound.Title.Resolve(activeCulture),
                configuration.NotFound.Description.Resolve(activeCulture),
                configuration.NotFound.HomeCtaLabel.Resolve(activeCulture),
                configuration.NotFound.HomeRoute),
            BuildDesignProfile(activeTheme),
            new AppShellTranslationsDto(
                ToDto(configuration.BrandName),
                ToDto(configuration.Tagline),
                new NotFoundTranslationsDto(
                    ToDto(configuration.NotFound.Title),
                    ToDto(configuration.NotFound.Description),
                    ToDto(configuration.NotFound.HomeCtaLabel))));
    }

    private AppShellLocalizationDto BuildLocalization(AppShellConfiguration configuration, string activeCulture)
    {
        var cultures = configuration.SupportedCultures
            .Select(code =>
            {
                var names = CultureNames.TryGetValue(code, out var value)
                    ? value
                    : (code.ToUpperInvariant(), code.ToUpperInvariant());

                return new SupportedCultureDto(
                    code,
                    names.Item1,
                    names.Item2,
                    _localizer.ResolveDirection(code),
                    code == configuration.DefaultCulture,
                    code == activeCulture);
            })
            .ToArray();

        return new AppShellLocalizationDto(
            configuration.DefaultCulture,
            activeCulture,
            _localizer.ResolveDirection(activeCulture),
            cultures);
    }

    private static IReadOnlyList<NavigationItemDto> MapNavigation(
        AppShellConfiguration configuration,
        string layout,
        string activeCulture)
    {
        return configuration.NavigationFor(layout)
            .Select(item => new NavigationItemDto(
                item.Key,
                item.Label.Resolve(activeCulture),
                item.Route,
                item.Icon,
                item.DisplayOrder,
                item.Layout,
                item.RequiresAuth,
                item.IsExternal,
                item.OpenInNewTab,
                item.ExactMatch))
            .ToArray();
    }

    private static IReadOnlyList<FooterGroupDto> MapFooter(AppShellConfiguration configuration, string activeCulture)
    {
        return configuration.FooterLinks
            .GroupBy(link => link.Group)
            .OrderBy(group => group.Min(link => link.DisplayOrder))
            .Select(group => new FooterGroupDto(
                group.Key,
                group
                    .OrderBy(link => link.DisplayOrder)
                    .Select(link => new FooterLinkDto(
                        link.Key,
                        link.Label.Resolve(activeCulture),
                        link.Url,
                        link.Icon,
                        link.Group,
                        link.DisplayOrder,
                        link.IsExternal,
                        link.OpenInNewTab))
                    .ToArray()))
            .ToArray();
    }

    private static PortfolioDesignProfileDto BuildDesignProfile(string activeTheme)
    {
        return new PortfolioDesignProfileDto(
            "Modern, simple SaaS/ERP product shell with confident spacing, a sticky responsive navbar, a clear footer, and business-system credibility.",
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
                ["navbar shadow on scroll", "mobile menu slide", "route transition fade", "active link underline", "theme toggle"]),
            new AccessibilityProfileDto(
                "en",
                "ar",
                SupportsRtl: true,
                SupportsLtr: true,
                RespectsReducedMotion: true));
    }

    private static string NormalizeTheme(string? theme, string fallback)
    {
        if (string.IsNullOrWhiteSpace(theme))
        {
            return fallback;
        }

        var normalizedTheme = theme.Trim().ToLowerInvariant();
        return SupportedThemes.Contains(normalizedTheme) ? normalizedTheme : fallback;
    }

    private static LocalizedText ToDomain(LocalizedTextDto input)
    {
        return new LocalizedText(input.En, input.Ar);
    }

    private static NavigationItem ToDomain(UpdateNavigationItemDto input)
    {
        return new NavigationItem(
            input.Key,
            ToDomain(input.Label),
            input.Route,
            input.Icon,
            input.DisplayOrder,
            input.Layout,
            input.RequiresAuth,
            input.IsExternal,
            input.OpenInNewTab,
            input.ExactMatch);
    }

    private static FooterLink ToDomain(UpdateFooterLinkDto input)
    {
        return new FooterLink(
            input.Key,
            ToDomain(input.Label),
            input.Url,
            input.Icon,
            input.Group,
            input.DisplayOrder,
            input.IsExternal,
            input.OpenInNewTab);
    }

    private static RouteDefinition ToDomain(UpdateRouteDefinitionDto input)
    {
        return new RouteDefinition(
            input.Path,
            input.Layout,
            ToDomain(input.Title),
            input.RequiresAuth,
            input.IsDynamic,
            input.DisplayOrder);
    }

    private static NotFoundContent ToDomain(UpdateNotFoundContentDto input)
    {
        return new NotFoundContent(
            ToDomain(input.Title),
            ToDomain(input.Description),
            ToDomain(input.HomeCtaLabel),
            input.HomeRoute);
    }

    private static LocalizedTextDto ToDto(LocalizedText value)
    {
        return new LocalizedTextDto(value.En, value.Ar);
    }
}
