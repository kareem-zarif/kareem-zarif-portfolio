using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// A business-value pillar shown on the home page (Story 2.1, section 5).
/// Explains why Kareem is valuable in business terms, not just technical ones.
/// </summary>
public sealed record BusinessValuePillar
{
    public BusinessValuePillar(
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
        var prefix = $"businessValue[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.Home.PillarKeyRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.Home.DisplayOrderInvalid"));
        }

        Title.Validate($"{prefix}.title", errors, 100);
        Description.Validate($"{prefix}.description", errors, 240);
    }
}
