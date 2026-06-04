using KareemPortfolio.Domain.Errors;
using KareemPortfolio.Domain.Exceptions;

namespace KareemPortfolio.Domain.PortfolioIdentity;

public sealed class PortfolioIdentityProfile
{
    public PortfolioIdentityProfile(
        LocalizedText fullName,
        LocalizedText professionalTitle,
        LocalizedText mainMessage,
        LocalizedText summary,
        IReadOnlyList<string> audienceFocus,
        IReadOnlyList<HeroCallToAction> callToActions)
    {
        FullName = fullName;
        ProfessionalTitle = professionalTitle;
        MainMessage = mainMessage;
        Summary = summary;
        AudienceFocus = audienceFocus.Select(Normalize).Where(value => value.Length > 0).ToArray();
        CallToActions = callToActions.OrderBy(action => action.DisplayOrder).ToArray();

        Validate();
    }

    public LocalizedText FullName { get; private set; }

    public LocalizedText ProfessionalTitle { get; private set; }

    public LocalizedText MainMessage { get; private set; }

    public LocalizedText Summary { get; private set; }

    public IReadOnlyList<string> AudienceFocus { get; private set; }

    public IReadOnlyList<HeroCallToAction> CallToActions { get; private set; }

    public void Update(
        LocalizedText fullName,
        LocalizedText professionalTitle,
        LocalizedText mainMessage,
        LocalizedText summary,
        IReadOnlyList<string> audienceFocus,
        IReadOnlyList<HeroCallToAction> callToActions)
    {
        FullName = fullName;
        ProfessionalTitle = professionalTitle;
        MainMessage = mainMessage;
        Summary = summary;
        AudienceFocus = audienceFocus.Select(Normalize).Where(value => value.Length > 0).ToArray();
        CallToActions = callToActions.OrderBy(action => action.DisplayOrder).ToArray();

        Validate();
    }

    private void Validate()
    {
        var errors = new List<PortfolioValidationError>();

        FullName.Validate(nameof(FullName), errors, 120);
        ProfessionalTitle.Validate(nameof(ProfessionalTitle), errors, 180);
        MainMessage.Validate(nameof(MainMessage), errors, 180);
        Summary.Validate(nameof(Summary), errors, 600);

        if (AudienceFocus.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(AudienceFocus), "Errors.Identity.AudienceFocusRequired"));
        }

        if (CallToActions.Count == 0)
        {
            errors.Add(new PortfolioValidationError(nameof(CallToActions), "Errors.Identity.CallToActionsRequired"));
        }

        for (var index = 0; index < CallToActions.Count; index++)
        {
            CallToActions[index].Validate(index, errors);
        }

        if (!CallToActions.Any(action => action.IsPrimary))
        {
            errors.Add(new PortfolioValidationError(nameof(CallToActions), "Errors.Identity.PrimaryCallToActionRequired"));
        }

        if (errors.Count > 0)
        {
            throw new PortfolioValidationException(PortfolioErrorCodes.IdentityValidationFailed, errors);
        }
    }

    private static string Normalize(string value)
    {
        return (value ?? string.Empty).Trim();
    }
}
