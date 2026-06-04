namespace KareemPortfolio.Application.Contracts.PortfolioIdentity;

public sealed record UpdatePortfolioIdentityDto(
    LocalizedTextDto FullName,
    LocalizedTextDto ProfessionalTitle,
    LocalizedTextDto MainMessage,
    LocalizedTextDto Summary,
    IReadOnlyList<string> AudienceFocus,
    IReadOnlyList<UpdateHeroCallToActionDto> CallToActions);

public sealed record UpdateHeroCallToActionDto(
    string Key,
    LocalizedTextDto Label,
    string Url,
    int DisplayOrder,
    bool IsPrimary,
    bool OpenInNewTab);
