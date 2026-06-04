using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.PortfolioIdentity;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Application.PortfolioIdentity;

public sealed class PortfolioIdentityAppService : IPortfolioIdentityAppService
{
    private static readonly string[] SupportedThemes = ["dark", "light"];

    private readonly IPortfolioIdentityRepository _repository;
    private readonly IPortfolioStringLocalizer _localizer;

    public PortfolioIdentityAppService(
        IPortfolioIdentityRepository repository,
        IPortfolioStringLocalizer localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<PortfolioIdentityDto> GetAsync(
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default)
    {
        var identity = await _repository.GetAsync(cancellationToken);
        return Map(identity, culture, theme);
    }

    public async Task<PortfolioIdentityDto> UpdateAsync(
        UpdatePortfolioIdentityDto input,
        string? culture,
        string? theme,
        CancellationToken cancellationToken = default)
    {
        var identity = await _repository.GetAsync(cancellationToken);

        identity.Update(
            ToDomain(input.FullName),
            ToDomain(input.ProfessionalTitle),
            ToDomain(input.MainMessage),
            ToDomain(input.Summary),
            input.AudienceFocus,
            input.CallToActions.Select(ToDomain).ToArray());

        await _repository.SaveAsync(identity, cancellationToken);

        return Map(identity, culture, theme);
    }

    private PortfolioIdentityDto Map(PortfolioIdentityProfile identity, string? culture, string? theme)
    {
        var normalizedCulture = _localizer.NormalizeCulture(culture);
        var requestedTheme = NormalizeTheme(theme);

        return new PortfolioIdentityDto(
            normalizedCulture,
            _localizer.ResolveDirection(normalizedCulture),
            identity.FullName.Resolve(normalizedCulture),
            identity.ProfessionalTitle.Resolve(normalizedCulture),
            identity.MainMessage.Resolve(normalizedCulture),
            identity.Summary.Resolve(normalizedCulture),
            identity.AudienceFocus,
            identity.CallToActions
                .Select(action => new HeroCallToActionDto(
                    action.Key,
                    action.Label.Resolve(normalizedCulture),
                    action.Url,
                    action.DisplayOrder,
                    action.IsPrimary,
                    action.OpenInNewTab))
                .ToArray(),
            BuildDesignProfile(requestedTheme),
            new PortfolioIdentityTranslationsDto(
                ToDto(identity.FullName),
                ToDto(identity.ProfessionalTitle),
                ToDto(identity.MainMessage),
                ToDto(identity.Summary)));
    }

    private static PortfolioDesignProfileDto BuildDesignProfile(string requestedTheme)
    {
        return new PortfolioDesignProfileDto(
            "Modern, simple SaaS/ERP product style with confident spacing, readable hierarchy, and business-system credibility.",
            requestedTheme,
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
                ["hero text reveal", "button hover", "section entrance", "theme toggle"]),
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

    private static LocalizedText ToDomain(LocalizedTextDto input)
    {
        return new LocalizedText(input.En, input.Ar);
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

    private static LocalizedTextDto ToDto(LocalizedText value)
    {
        return new LocalizedTextDto(value.En, value.Ar);
    }
}
