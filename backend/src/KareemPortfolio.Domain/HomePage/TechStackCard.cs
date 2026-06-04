using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// Tech-stack quick card shown on the home page (Story 2.1, section 2).
/// Primary cards are visually stronger than secondary ones on the frontend.
/// </summary>
public sealed record TechStackCard
{
    public TechStackCard(
        string key,
        LocalizedText name,
        LocalizedText category,
        LocalizedText description,
        string icon,
        int displayOrder,
        bool isPrimary)
    {
        Key = (key ?? string.Empty).Trim();
        Name = name;
        Category = category;
        Description = description;
        Icon = (icon ?? string.Empty).Trim();
        DisplayOrder = displayOrder;
        IsPrimary = isPrimary;
    }

    public string Key { get; init; }

    public LocalizedText Name { get; init; }

    public LocalizedText Category { get; init; }

    public LocalizedText Description { get; init; }

    public string Icon { get; init; }

    public int DisplayOrder { get; init; }

    public bool IsPrimary { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"techStack[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.Home.TechCardKeyRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.Home.DisplayOrderInvalid"));
        }

        Name.Validate($"{prefix}.name", errors, 80);
        Category.Validate($"{prefix}.category", errors, 80);
        Description.Validate($"{prefix}.description", errors, 200);
    }
}
