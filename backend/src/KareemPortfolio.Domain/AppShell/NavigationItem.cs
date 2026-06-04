using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.AppShell;

public sealed record NavigationItem
{
    public NavigationItem(
        string key,
        LocalizedText label,
        string route,
        string icon,
        int displayOrder,
        string layout,
        bool requiresAuth,
        bool isExternal,
        bool openInNewTab,
        bool exactMatch)
    {
        Key = (key ?? string.Empty).Trim();
        Label = label;
        Route = (route ?? string.Empty).Trim();
        Icon = (icon ?? string.Empty).Trim();
        DisplayOrder = displayOrder;
        Layout = LayoutAreas.Normalize(layout);
        RequiresAuth = requiresAuth;
        IsExternal = isExternal;
        OpenInNewTab = openInNewTab;
        ExactMatch = exactMatch;
    }

    public string Key { get; init; }

    public LocalizedText Label { get; init; }

    public string Route { get; init; }

    public string Icon { get; init; }

    public int DisplayOrder { get; init; }

    public string Layout { get; init; }

    public bool RequiresAuth { get; init; }

    public bool IsExternal { get; init; }

    public bool OpenInNewTab { get; init; }

    public bool ExactMatch { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"navigation[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.AppShell.NavigationKeyRequired"));
        }

        if (string.IsNullOrWhiteSpace(Route))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.route", "Errors.AppShell.NavigationRouteRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.AppShell.DisplayOrderInvalid"));
        }

        Label.Validate($"{prefix}.label", errors, 80);
    }
}
