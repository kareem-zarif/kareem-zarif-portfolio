using KareemPortfolio.Domain.Errors;
using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.AppShell;

/// <summary>
/// Aggregate root for Story 1.2 - App Shell, Routing, and Layout.
/// Owns the brand, the supported cultures/themes, the public and admin
/// navigation, the footer links, the route registry, and the 404 content
/// that the Angular shell consumes to build its layouts.
/// </summary>
public sealed class AppShellConfiguration
{
    public AppShellConfiguration(
        LocalizedText brandName,
        string brandInitials,
        LocalizedText tagline,
        string defaultCulture,
        IReadOnlyList<string> supportedCultures,
        string defaultTheme,
        IReadOnlyList<string> supportedThemes,
        IReadOnlyList<NavigationItem> navigation,
        IReadOnlyList<FooterLink> footerLinks,
        IReadOnlyList<RouteDefinition> routes,
        NotFoundContent notFound)
    {
        Apply(
            brandName,
            brandInitials,
            tagline,
            defaultCulture,
            supportedCultures,
            defaultTheme,
            supportedThemes,
            navigation,
            footerLinks,
            routes,
            notFound);
    }

    public LocalizedText BrandName { get; private set; } = null!;

    public string BrandInitials { get; private set; } = null!;

    public LocalizedText Tagline { get; private set; } = null!;

    public string DefaultCulture { get; private set; } = null!;

    public IReadOnlyList<string> SupportedCultures { get; private set; } = null!;

    public string DefaultTheme { get; private set; } = null!;

    public IReadOnlyList<string> SupportedThemes { get; private set; } = null!;

    public IReadOnlyList<NavigationItem> Navigation { get; private set; } = null!;

    public IReadOnlyList<FooterLink> FooterLinks { get; private set; } = null!;

    public IReadOnlyList<RouteDefinition> Routes { get; private set; } = null!;

    public NotFoundContent NotFound { get; private set; } = null!;

    public IEnumerable<NavigationItem> NavigationFor(string layout)
    {
        var normalized = LayoutAreas.Normalize(layout);
        return Navigation.Where(item => item.Layout == normalized);
    }

    public void Update(
        LocalizedText brandName,
        string brandInitials,
        LocalizedText tagline,
        string defaultCulture,
        IReadOnlyList<string> supportedCultures,
        string defaultTheme,
        IReadOnlyList<string> supportedThemes,
        IReadOnlyList<NavigationItem> navigation,
        IReadOnlyList<FooterLink> footerLinks,
        IReadOnlyList<RouteDefinition> routes,
        NotFoundContent notFound)
    {
        Apply(
            brandName,
            brandInitials,
            tagline,
            defaultCulture,
            supportedCultures,
            defaultTheme,
            supportedThemes,
            navigation,
            footerLinks,
            routes,
            notFound);
    }

    private void Apply(
        LocalizedText brandName,
        string brandInitials,
        LocalizedText tagline,
        string defaultCulture,
        IReadOnlyList<string> supportedCultures,
        string defaultTheme,
        IReadOnlyList<string> supportedThemes,
        IReadOnlyList<NavigationItem> navigation,
        IReadOnlyList<FooterLink> footerLinks,
        IReadOnlyList<RouteDefinition> routes,
        NotFoundContent notFound)
    {
        BrandName = brandName;
        BrandInitials = (brandInitials ?? string.Empty).Trim();
        Tagline = tagline;
        DefaultCulture = NormalizeToken(defaultCulture);
        SupportedCultures = NormalizeTokens(supportedCultures);
        DefaultTheme = NormalizeToken(defaultTheme);
        SupportedThemes = NormalizeTokens(supportedThemes);
        Navigation = navigation.OrderBy(item => item.DisplayOrder).ToArray();
        FooterLinks = footerLinks.OrderBy(link => link.DisplayOrder).ToArray();
        Routes = routes.OrderBy(route => route.DisplayOrder).ToArray();
        NotFound = notFound;

        Validate();
    }

    private void Validate()
    {
        var errors = new List<PortfolioValidationError>();

        BrandName.Validate(nameof(BrandName), errors, 120);
        Tagline.Validate(nameof(Tagline), errors, 180);

        if (string.IsNullOrWhiteSpace(BrandInitials) || BrandInitials.Length > 4)
        {
            errors.Add(new PortfolioValidationError(nameof(BrandInitials), "Errors.AppShell.BrandInitialsInvalid"));
        }

        if (SupportedCultures.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(SupportedCultures), "Errors.AppShell.SupportedCulturesRequired"));
        }
        else if (!SupportedCultures.Contains(DefaultCulture))
        {
            errors.Add(new PortfolioValidationError(nameof(DefaultCulture), "Errors.AppShell.DefaultCultureNotSupported"));
        }

        if (SupportedThemes.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(SupportedThemes), "Errors.AppShell.SupportedThemesRequired"));
        }
        else if (!SupportedThemes.Contains(DefaultTheme))
        {
            errors.Add(new PortfolioValidationError(nameof(DefaultTheme), "Errors.AppShell.DefaultThemeNotSupported"));
        }

        if (!Navigation.Any(item => item.Layout == LayoutAreas.Public))
        {
            errors.Add(new PortfolioValidationError(nameof(Navigation), "Errors.AppShell.PublicNavigationRequired"));
        }

        if (FooterLinks.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(FooterLinks), "Errors.AppShell.FooterLinksRequired"));
        }

        for (var index = 0; index < Navigation.Count; index++)
        {
            Navigation[index].Validate(index, errors);
        }

        for (var index = 0; index < FooterLinks.Count; index++)
        {
            FooterLinks[index].Validate(index, errors);
        }

        for (var index = 0; index < Routes.Count; index++)
        {
            Routes[index].Validate(index, errors);
        }

        NotFound.Validate(errors);

        if (errors.Count > 0)
        {
            throw new PortfolioValidationException(PortfolioErrorCodes.AppShellValidationFailed, errors);
        }
    }

    private static string NormalizeToken(string value)
    {
        return (value ?? string.Empty).Trim().ToLowerInvariant();
    }

    private static IReadOnlyList<string> NormalizeTokens(IReadOnlyList<string> values)
    {
        return values
            .Select(NormalizeToken)
            .Where(value => value.Length > 0)
            .Distinct()
            .ToArray();
    }
}
