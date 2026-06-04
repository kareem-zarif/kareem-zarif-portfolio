namespace KareemPortfolio.Domain.AppShell;

public static class LayoutAreas
{
    public const string Public = "public";
    public const string Admin = "admin";

    public static readonly IReadOnlyList<string> All = [Public, Admin];

    public static string Normalize(string? value)
    {
        var normalized = (value ?? string.Empty).Trim().ToLowerInvariant();
        return All.Contains(normalized) ? normalized : Public;
    }
}

public static class FooterGroups
{
    public const string Navigate = "navigate";
    public const string Social = "social";
    public const string Contact = "contact";
    public const string Resources = "resources";

    public static readonly IReadOnlyList<string> All = [Navigate, Social, Contact, Resources];

    public static string Normalize(string? value)
    {
        var normalized = (value ?? string.Empty).Trim().ToLowerInvariant();
        return All.Contains(normalized) ? normalized : Navigate;
    }
}
