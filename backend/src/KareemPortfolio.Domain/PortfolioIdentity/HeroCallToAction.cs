using KareemPortfolio.Domain.Exceptions;

namespace KareemPortfolio.Domain.PortfolioIdentity;

public sealed record HeroCallToAction
{
    public HeroCallToAction(
        string key,
        LocalizedText label,
        string url,
        int displayOrder,
        bool isPrimary,
        bool openInNewTab)
    {
        Key = (key ?? string.Empty).Trim();
        Label = label;
        Url = (url ?? string.Empty).Trim();
        DisplayOrder = displayOrder;
        IsPrimary = isPrimary;
        OpenInNewTab = openInNewTab;
    }

    public string Key { get; init; }

    public LocalizedText Label { get; init; }

    public string Url { get; init; }

    public int DisplayOrder { get; init; }

    public bool IsPrimary { get; init; }

    public bool OpenInNewTab { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"callToActions[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.CallToAction.KeyRequired"));
        }

        if (string.IsNullOrWhiteSpace(Url))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.url", "Errors.CallToAction.UrlRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.CallToAction.DisplayOrderInvalid"));
        }

        Label.Validate($"{prefix}.label", errors, 80);
    }
}
