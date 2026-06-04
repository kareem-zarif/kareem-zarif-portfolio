using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.AppShell;

public sealed record FooterLink
{
    public FooterLink(
        string key,
        LocalizedText label,
        string url,
        string icon,
        string group,
        int displayOrder,
        bool isExternal,
        bool openInNewTab)
    {
        Key = (key ?? string.Empty).Trim();
        Label = label;
        Url = (url ?? string.Empty).Trim();
        Icon = (icon ?? string.Empty).Trim();
        Group = FooterGroups.Normalize(group);
        DisplayOrder = displayOrder;
        IsExternal = isExternal;
        OpenInNewTab = openInNewTab;
    }

    public string Key { get; init; }

    public LocalizedText Label { get; init; }

    public string Url { get; init; }

    public string Icon { get; init; }

    public string Group { get; init; }

    public int DisplayOrder { get; init; }

    public bool IsExternal { get; init; }

    public bool OpenInNewTab { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"footerLinks[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.AppShell.FooterKeyRequired"));
        }

        if (string.IsNullOrWhiteSpace(Url))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.url", "Errors.AppShell.FooterUrlRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.AppShell.DisplayOrderInvalid"));
        }

        Label.Validate($"{prefix}.label", errors, 80);
    }
}
