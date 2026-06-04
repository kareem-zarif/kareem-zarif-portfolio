using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.AppShell;

public sealed record RouteDefinition
{
    public RouteDefinition(
        string path,
        string layout,
        LocalizedText title,
        bool requiresAuth,
        bool isDynamic,
        int displayOrder)
    {
        Path = (path ?? string.Empty).Trim();
        Layout = LayoutAreas.Normalize(layout);
        Title = title;
        RequiresAuth = requiresAuth;
        IsDynamic = isDynamic;
        DisplayOrder = displayOrder;
    }

    public string Path { get; init; }

    public string Layout { get; init; }

    public LocalizedText Title { get; init; }

    public bool RequiresAuth { get; init; }

    public bool IsDynamic { get; init; }

    public int DisplayOrder { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"routes[{index}]";

        if (string.IsNullOrWhiteSpace(Path))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.path", "Errors.AppShell.RoutePathRequired"));
        }
        else if (!Path.StartsWith('/'))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.path", "Errors.AppShell.RoutePathInvalid"));
        }

        Title.Validate($"{prefix}.title", errors, 120);
    }
}
