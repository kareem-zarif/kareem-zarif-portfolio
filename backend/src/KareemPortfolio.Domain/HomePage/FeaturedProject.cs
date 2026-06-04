using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Domain.HomePage;

/// <summary>
/// A curated featured project teaser shown on the home page (Story 2.1,
/// section 3) and reused by the ERP highlight (section 4). The full case
/// study lives in the Projects epic; this is the home-page summary only.
/// </summary>
public sealed record FeaturedProject
{
    public FeaturedProject(
        string key,
        string slug,
        LocalizedText title,
        LocalizedText summary,
        LocalizedText businessValue,
        string projectType,
        IReadOnlyList<string> techStack,
        string githubUrl,
        string liveDemoUrl,
        string caseStudyUrl,
        int displayOrder,
        bool isErp)
    {
        Key = (key ?? string.Empty).Trim();
        Slug = (slug ?? string.Empty).Trim().ToLowerInvariant();
        Title = title;
        Summary = summary;
        BusinessValue = businessValue;
        ProjectType = (projectType ?? string.Empty).Trim();
        TechStack = (techStack ?? [])
            .Select(value => (value ?? string.Empty).Trim())
            .Where(value => value.Length > 0)
            .ToArray();
        GithubUrl = (githubUrl ?? string.Empty).Trim();
        LiveDemoUrl = (liveDemoUrl ?? string.Empty).Trim();
        CaseStudyUrl = (caseStudyUrl ?? string.Empty).Trim();
        DisplayOrder = displayOrder;
        IsErp = isErp;
    }

    public string Key { get; init; }

    public string Slug { get; init; }

    public LocalizedText Title { get; init; }

    public LocalizedText Summary { get; init; }

    public LocalizedText BusinessValue { get; init; }

    public string ProjectType { get; init; }

    public IReadOnlyList<string> TechStack { get; init; }

    public string GithubUrl { get; init; }

    public string LiveDemoUrl { get; init; }

    public string CaseStudyUrl { get; init; }

    public int DisplayOrder { get; init; }

    public bool IsErp { get; init; }

    public void Validate(int index, ICollection<PortfolioValidationError> errors)
    {
        var prefix = $"featuredProjects[{index}]";

        if (string.IsNullOrWhiteSpace(Key))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.key", "Errors.Home.ProjectKeyRequired"));
        }

        if (string.IsNullOrWhiteSpace(Slug))
        {
            errors.Add(new PortfolioValidationError($"{prefix}.slug", "Errors.Home.ProjectSlugRequired"));
        }

        if (DisplayOrder < 0)
        {
            errors.Add(new PortfolioValidationError($"{prefix}.displayOrder", "Errors.Home.DisplayOrderInvalid"));
        }

        Title.Validate($"{prefix}.title", errors, 120);
        Summary.Validate($"{prefix}.summary", errors, 320);
        BusinessValue.Validate($"{prefix}.businessValue", errors, 200);
    }
}
