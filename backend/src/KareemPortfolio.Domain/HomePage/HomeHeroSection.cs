using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// Hero band shown above the fold on the home page (Story 2.1, section 1).
/// Reuses the shared <see cref="HeroCallToAction"/> value object so the home
/// hero and the identity hero stay consistent, and adds quick proof stats.
/// </summary>
public sealed record HomeHeroSection
{
    public HomeHeroSection(
        LocalizedText eyebrow,
        LocalizedText headline,
        LocalizedText subheadline,
        IReadOnlyList<HeroCallToAction> actions,
        IReadOnlyList<HomeHeroStat> stats,
        bool isVisible)
    {
        Eyebrow = eyebrow;
        Headline = headline;
        Subheadline = subheadline;
        Actions = actions.OrderBy(action => action.DisplayOrder).ToArray();
        Stats = stats.OrderBy(stat => stat.DisplayOrder).ToArray();
        IsVisible = isVisible;
    }

    public LocalizedText Eyebrow { get; init; }

    public LocalizedText Headline { get; init; }

    public LocalizedText Subheadline { get; init; }

    public IReadOnlyList<HeroCallToAction> Actions { get; init; }

    public IReadOnlyList<HomeHeroStat> Stats { get; init; }

    public bool IsVisible { get; init; }

    public void Validate(ICollection<PortfolioValidationError> errors)
    {
        Eyebrow.Validate("hero.eyebrow", errors, 80);
        Headline.Validate("hero.headline", errors, 180);
        Subheadline.Validate("hero.subheadline", errors, 400);

        if (Actions.Count == 0)
        {
            errors.Add(new PortfolioValidationError("hero.actions", "Errors.Home.HeroActionsRequired"));
        }

        if (!Actions.Any(action => action.IsPrimary))
        {
            errors.Add(new PortfolioValidationError("hero.actions", "Errors.Home.PrimaryActionRequired"));
        }

        for (var index = 0; index < Actions.Count; index++)
        {
            Actions[index].Validate(index, errors);
        }

        for (var index = 0; index < Stats.Count; index++)
        {
            Stats[index].Validate(index, errors);
        }
    }
}

/// <summary>
/// A single headline metric rendered in the hero (e.g. "5+ business systems").
/// </summary>
public sealed record HomeHeroStat
{
    public HomeHeroStat(string key, string value, LocalizedText label, int displayOrder)
    {
        Key = (key ?? string.Empty).Trim();
        Value = (value ?? string.Empty).Trim();
        Label = label;
        DisplayOrder = displayOrder;
    }

    public string Key { get; init; }

    public string Value { get; init; }

    public LocalizedText Label { get; init; }

    public int DisplayOrder { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"hero.stats[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.Home.StatKeyRequired"));
        }

        if (string.IsNullOrWhiteSpace(Value))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.value", "Errors.Home.StatValueRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.Home.DisplayOrderInvalid"));
        }

        Label.Validate($"{prefix}.label", errors, 80);
    }
}
