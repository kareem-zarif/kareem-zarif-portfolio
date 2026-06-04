using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// ERP experience highlight band (Story 2.1, section 4). Surfaces the
/// strongest proof of business-oriented full-stack work with workflow cards
/// and a link to the dedicated ERP case study.
/// </summary>
public sealed record ErpHighlight
{
    public ErpHighlight(
        LocalizedText title,
        LocalizedText description,
        IReadOnlyList<ErpHighlightCard> cards,
        string projectSlug,
        string caseStudyUrl,
        bool isVisible)
    {
        Title = title;
        Description = description;
        Cards = cards.OrderBy(card => card.DisplayOrder).ToArray();
        ProjectSlug = (projectSlug ?? string.Empty).Trim().ToLowerInvariant();
        CaseStudyUrl = (caseStudyUrl ?? string.Empty).Trim();
        IsVisible = isVisible;
    }

    public LocalizedText Title { get; init; }

    public LocalizedText Description { get; init; }

    public IReadOnlyList<ErpHighlightCard> Cards { get; init; }

    public string ProjectSlug { get; init; }

    public string CaseStudyUrl { get; init; }

    public bool IsVisible { get; init; }

    public void Validate(ICollection<PortfolioValidationError> errors)
    {
        Title.Validate("erpHighlight.title", errors, 120);
        Description.Validate("erpHighlight.description", errors, 400);

        for (var index = 0; index < Cards.Count; index++)
        {
            Cards[index].Validate(index, errors);
        }
    }
}

/// <summary>
/// A single architecture/workflow/security card inside the ERP highlight.
/// </summary>
public sealed record ErpHighlightCard
{
    public ErpHighlightCard(
        string key,
        LocalizedText title,
        LocalizedText description,
        string icon,
        int displayOrder)
    {
        Key = (key ?? string.Empty).Trim();
        Title = title;
        Description = description;
        Icon = (icon ?? string.Empty).Trim();
        DisplayOrder = displayOrder;
    }

    public string Key { get; init; }

    public LocalizedText Title { get; init; }

    public LocalizedText Description { get; init; }

    public string Icon { get; init; }

    public int DisplayOrder { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"erpHighlight.cards[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.Home.ErpCardKeyRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.Home.DisplayOrderInvalid"));
        }

        Title.Validate($"{prefix}.title", errors, 100);
        Description.Validate($"{prefix}.description", errors, 240);
    }
}
