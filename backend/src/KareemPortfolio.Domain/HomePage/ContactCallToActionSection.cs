using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// Closing contact call-to-action band on the home page (Story 2.1,
/// section 6). Drives recruiters and clients to the contact page.
/// </summary>
public sealed record ContactCallToActionSection
{
    public ContactCallToActionSection(
        LocalizedText title,
        LocalizedText description,
        LocalizedText primaryLabel,
        string primaryUrl,
        LocalizedText secondaryLabel,
        string secondaryUrl,
        bool isVisible)
    {
        Title = title;
        Description = description;
        PrimaryLabel = primaryLabel;
        PrimaryUrl = (primaryUrl ?? string.Empty).Trim();
        SecondaryLabel = secondaryLabel;
        SecondaryUrl = (secondaryUrl ?? string.Empty).Trim();
        IsVisible = isVisible;
    }

    public LocalizedText Title { get; init; }

    public LocalizedText Description { get; init; }

    public LocalizedText PrimaryLabel { get; init; }

    public string PrimaryUrl { get; init; }

    public LocalizedText SecondaryLabel { get; init; }

    public string SecondaryUrl { get; init; }

    public bool IsVisible { get; init; }

    public void Validate(ICollection<PortfolioValidationError> errors)
    {
        Title.Validate("contactCta.title", errors, 120);
        Description.Validate("contactCta.description", errors, 320);
        PrimaryLabel.Validate("contactCta.primaryLabel", errors, 60);

        if (string.IsNullOrWhiteSpace(PrimaryUrl))
        {
            errors.Add(new PortfolioValidationError("contactCta.primaryUrl", "Errors.Home.ContactPrimaryUrlRequired"));
        }
    }
}
