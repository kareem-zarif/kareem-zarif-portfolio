namespace KareemPortfolio.Application.Contracts.PortfolioIdentity;

public sealed record PortfolioIdentityDto(
    string Culture,
    string Direction,
    string FullName,
    string ProfessionalTitle,
    string MainMessage,
    string Summary,
    IReadOnlyList<string> AudienceFocus,
    IReadOnlyList<HeroCallToActionDto> CallToActions,
    PortfolioDesignProfileDto Design,
    PortfolioIdentityTranslationsDto Translations);

public sealed record HeroCallToActionDto(
    string Key,
    string Label,
    string Url,
    int DisplayOrder,
    bool IsPrimary,
    bool OpenInNewTab);

public sealed record PortfolioDesignProfileDto(
    string VisualDirection,
    string RequestedTheme,
    IReadOnlyList<string> SupportedThemes,
    IReadOnlyList<ThemeTokenDto> ThemeTokens,
    IReadOnlyList<ResponsiveBreakpointDto> Breakpoints,
    MotionProfileDto Motion,
    AccessibilityProfileDto Accessibility);

public sealed record ThemeTokenDto(
    string Theme,
    string Background,
    string Surface,
    string Text,
    string MutedText,
    string Primary,
    string Accent,
    string Border);

public sealed record ResponsiveBreakpointDto(string Name, int MinWidthPx, string IntendedDevice);

public sealed record MotionProfileDto(
    string Intensity,
    int DurationMs,
    string Easing,
    IReadOnlyList<string> RecommendedUses);

public sealed record AccessibilityProfileDto(
    string DefaultLanguage,
    string SecondaryLanguage,
    bool SupportsRtl,
    bool SupportsLtr,
    bool RespectsReducedMotion);

public sealed record PortfolioIdentityTranslationsDto(
    LocalizedTextDto FullName,
    LocalizedTextDto ProfessionalTitle,
    LocalizedTextDto MainMessage,
    LocalizedTextDto Summary);
