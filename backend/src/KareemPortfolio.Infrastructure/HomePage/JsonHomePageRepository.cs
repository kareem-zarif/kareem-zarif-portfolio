using System.Text.Json;
using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Domain.HomePage;
using KareemPortfolio.Domain.PortfolioIdentity;
using Microsoft.Extensions.Hosting;

namespace KareemPortfolio.Infrastructure.HomePage;

public sealed class JsonHomePageRepository : IHomePageRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonHomePageRepository(IHostEnvironment hostEnvironment)
    {
        _filePath = Path.Combine(hostEnvironment.ContentRootPath, "App_Data", "home-page.json");
    }

    public async Task<HomePageContent> GetAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
        {
            var defaultContent = HomePageDefaults.Create();
            await SaveAsync(defaultContent, cancellationToken);
            return defaultContent;
        }

        await using var stream = File.OpenRead(_filePath);
        var model = await JsonSerializer.DeserializeAsync<HomePageStorageModel>(
            stream,
            JsonOptions,
            cancellationToken);

        return model is null ? HomePageDefaults.Create() : model.ToDomain();
    }

    public async Task SaveAsync(HomePageContent content, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(
            stream,
            HomePageStorageModel.FromDomain(content),
            JsonOptions,
            cancellationToken);
    }
}

internal sealed record HomePageStorageModel(
    HomeHeroSectionStorageModel Hero,
    IReadOnlyList<TechStackCardStorageModel> TechStack,
    IReadOnlyList<FeaturedProjectStorageModel> FeaturedProjects,
    ErpHighlightStorageModel ErpHighlight,
    IReadOnlyList<BusinessValuePillarStorageModel> BusinessValue,
    ContactCallToActionStorageModel ContactCallToAction)
{
    public HomePageContent ToDomain()
    {
        return new HomePageContent(
            Hero.ToDomain(),
            TechStack.Select(card => card.ToDomain()).ToArray(),
            FeaturedProjects.Select(project => project.ToDomain()).ToArray(),
            ErpHighlight.ToDomain(),
            BusinessValue.Select(pillar => pillar.ToDomain()).ToArray(),
            ContactCallToAction.ToDomain());
    }

    public static HomePageStorageModel FromDomain(HomePageContent content)
    {
        return new HomePageStorageModel(
            HomeHeroSectionStorageModel.FromDomain(content.Hero),
            content.TechStack.Select(TechStackCardStorageModel.FromDomain).ToArray(),
            content.FeaturedProjects.Select(FeaturedProjectStorageModel.FromDomain).ToArray(),
            ErpHighlightStorageModel.FromDomain(content.ErpHighlight),
            content.BusinessValue.Select(BusinessValuePillarStorageModel.FromDomain).ToArray(),
            ContactCallToActionStorageModel.FromDomain(content.ContactCallToAction));
    }
}

internal sealed record LocalizedTextStorageModel(string En, string Ar)
{
    public LocalizedText ToDomain() => new(En, Ar);

    public static LocalizedTextStorageModel FromDomain(LocalizedText value) => new(value.En, value.Ar);
}

internal sealed record HeroCallToActionStorageModel(
    string Key,
    LocalizedTextStorageModel Label,
    string Url,
    int DisplayOrder,
    bool IsPrimary,
    bool OpenInNewTab)
{
    public HeroCallToAction ToDomain()
        => new(Key, Label.ToDomain(), Url, DisplayOrder, IsPrimary, OpenInNewTab);

    public static HeroCallToActionStorageModel FromDomain(HeroCallToAction value)
        => new(Key: value.Key, Label: LocalizedTextStorageModel.FromDomain(value.Label), Url: value.Url, DisplayOrder: value.DisplayOrder, IsPrimary: value.IsPrimary, OpenInNewTab: value.OpenInNewTab);
}

internal sealed record HomeHeroStatStorageModel(
    string Key,
    string Value,
    LocalizedTextStorageModel Label,
    int DisplayOrder)
{
    public HomeHeroStat ToDomain() => new(Key, Value, Label.ToDomain(), DisplayOrder);

    public static HomeHeroStatStorageModel FromDomain(HomeHeroStat value)
        => new(value.Key, value.Value, LocalizedTextStorageModel.FromDomain(value.Label), value.DisplayOrder);
}

internal sealed record HomeHeroSectionStorageModel(
    LocalizedTextStorageModel Eyebrow,
    LocalizedTextStorageModel Headline,
    LocalizedTextStorageModel Subheadline,
    IReadOnlyList<HeroCallToActionStorageModel> Actions,
    IReadOnlyList<HomeHeroStatStorageModel> Stats,
    bool IsVisible)
{
    public HomeHeroSection ToDomain()
        => new(
            Eyebrow.ToDomain(),
            Headline.ToDomain(),
            Subheadline.ToDomain(),
            Actions.Select(action => action.ToDomain()).ToArray(),
            Stats.Select(stat => stat.ToDomain()).ToArray(),
            IsVisible);

    public static HomeHeroSectionStorageModel FromDomain(HomeHeroSection value)
        => new(
            LocalizedTextStorageModel.FromDomain(value.Eyebrow),
            LocalizedTextStorageModel.FromDomain(value.Headline),
            LocalizedTextStorageModel.FromDomain(value.Subheadline),
            value.Actions.Select(HeroCallToActionStorageModel.FromDomain).ToArray(),
            value.Stats.Select(HomeHeroStatStorageModel.FromDomain).ToArray(),
            value.IsVisible);
}

internal sealed record TechStackCardStorageModel(
    string Key,
    LocalizedTextStorageModel Name,
    LocalizedTextStorageModel Category,
    LocalizedTextStorageModel Description,
    string Icon,
    int DisplayOrder,
    bool IsPrimary)
{
    public TechStackCard ToDomain()
        => new(Key, Name.ToDomain(), Category.ToDomain(), Description.ToDomain(), Icon, DisplayOrder, IsPrimary);

    public static TechStackCardStorageModel FromDomain(TechStackCard value)
        => new(
            value.Key,
            LocalizedTextStorageModel.FromDomain(value.Name),
            LocalizedTextStorageModel.FromDomain(value.Category),
            LocalizedTextStorageModel.FromDomain(value.Description),
            value.Icon,
            value.DisplayOrder,
            value.IsPrimary);
}

internal sealed record FeaturedProjectStorageModel(
    string Key,
    string Slug,
    LocalizedTextStorageModel Title,
    LocalizedTextStorageModel Summary,
    LocalizedTextStorageModel BusinessValue,
    string ProjectType,
    IReadOnlyList<string> TechStack,
    string GithubUrl,
    string LiveDemoUrl,
    string CaseStudyUrl,
    int DisplayOrder,
    bool IsErp)
{
    public FeaturedProject ToDomain()
        => new(
            Key,
            Slug,
            Title.ToDomain(),
            Summary.ToDomain(),
            BusinessValue.ToDomain(),
            ProjectType,
            TechStack,
            GithubUrl,
            LiveDemoUrl,
            CaseStudyUrl,
            DisplayOrder,
            IsErp);

    public static FeaturedProjectStorageModel FromDomain(FeaturedProject value)
        => new(
            value.Key,
            value.Slug,
            LocalizedTextStorageModel.FromDomain(value.Title),
            LocalizedTextStorageModel.FromDomain(value.Summary),
            LocalizedTextStorageModel.FromDomain(value.BusinessValue),
            value.ProjectType,
            value.TechStack,
            value.GithubUrl,
            value.LiveDemoUrl,
            value.CaseStudyUrl,
            value.DisplayOrder,
            value.IsErp);
}

internal sealed record ErpHighlightCardStorageModel(
    string Key,
    LocalizedTextStorageModel Title,
    LocalizedTextStorageModel Description,
    string Icon,
    int DisplayOrder)
{
    public ErpHighlightCard ToDomain()
        => new(Key, Title.ToDomain(), Description.ToDomain(), Icon, DisplayOrder);

    public static ErpHighlightCardStorageModel FromDomain(ErpHighlightCard value)
        => new(
            value.Key,
            LocalizedTextStorageModel.FromDomain(value.Title),
            LocalizedTextStorageModel.FromDomain(value.Description),
            value.Icon,
            value.DisplayOrder);
}

internal sealed record ErpHighlightStorageModel(
    LocalizedTextStorageModel Title,
    LocalizedTextStorageModel Description,
    IReadOnlyList<ErpHighlightCardStorageModel> Cards,
    string ProjectSlug,
    string CaseStudyUrl,
    bool IsVisible)
{
    public ErpHighlight ToDomain()
        => new(
            Title.ToDomain(),
            Description.ToDomain(),
            Cards.Select(card => card.ToDomain()).ToArray(),
            ProjectSlug,
            CaseStudyUrl,
            IsVisible);

    public static ErpHighlightStorageModel FromDomain(ErpHighlight value)
        => new(
            LocalizedTextStorageModel.FromDomain(value.Title),
            LocalizedTextStorageModel.FromDomain(value.Description),
            value.Cards.Select(ErpHighlightCardStorageModel.FromDomain).ToArray(),
            value.ProjectSlug,
            value.CaseStudyUrl,
            value.IsVisible);
}

internal sealed record BusinessValuePillarStorageModel(
    string Key,
    LocalizedTextStorageModel Title,
    LocalizedTextStorageModel Description,
    string Icon,
    int DisplayOrder)
{
    public BusinessValuePillar ToDomain()
        => new(Key, Title.ToDomain(), Description.ToDomain(), Icon, DisplayOrder);

    public static BusinessValuePillarStorageModel FromDomain(BusinessValuePillar value)
        => new(
            value.Key,
            LocalizedTextStorageModel.FromDomain(value.Title),
            LocalizedTextStorageModel.FromDomain(value.Description),
            value.Icon,
            value.DisplayOrder);
}

internal sealed record ContactCallToActionStorageModel(
    LocalizedTextStorageModel Title,
    LocalizedTextStorageModel Description,
    LocalizedTextStorageModel PrimaryLabel,
    string PrimaryUrl,
    LocalizedTextStorageModel SecondaryLabel,
    string SecondaryUrl,
    bool IsVisible)
{
    public ContactCallToActionSection ToDomain()
        => new(
            Title.ToDomain(),
            Description.ToDomain(),
            PrimaryLabel.ToDomain(),
            PrimaryUrl,
            SecondaryLabel.ToDomain(),
            SecondaryUrl,
            IsVisible);

    public static ContactCallToActionStorageModel FromDomain(ContactCallToActionSection value)
        => new(
            LocalizedTextStorageModel.FromDomain(value.Title),
            LocalizedTextStorageModel.FromDomain(value.Description),
            LocalizedTextStorageModel.FromDomain(value.PrimaryLabel),
            value.PrimaryUrl,
            LocalizedTextStorageModel.FromDomain(value.SecondaryLabel),
            value.SecondaryUrl,
            value.IsVisible);
}
