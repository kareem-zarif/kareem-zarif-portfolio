using System.Text.Json;
using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Domain.AppShell;
using KareemPortfolio.Infrastructure.PortfolioIdentity;
using Microsoft.Extensions.Hosting;

namespace KareemPortfolio.Infrastructure.AppShell;

public sealed class JsonAppShellRepository : IAppShellRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonAppShellRepository(IHostEnvironment hostEnvironment)
    {
        _filePath = Path.Combine(hostEnvironment.ContentRootPath, "App_Data", "app-shell.json");
    }

    public async Task<AppShellConfiguration> GetAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
        {
            var defaults = AppShellDefaults.Create();
            await SaveAsync(defaults, cancellationToken);
            return defaults;
        }

        await using var stream = File.OpenRead(_filePath);
        var model = await JsonSerializer.DeserializeAsync<AppShellStorageModel>(stream, JsonOptions, cancellationToken);

        return model is null ? AppShellDefaults.Create() : model.ToDomain();
    }

    public async Task SaveAsync(AppShellConfiguration configuration, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(
            stream,
            AppShellStorageModel.FromDomain(configuration),
            JsonOptions,
            cancellationToken);
    }
}

internal sealed record AppShellStorageModel(
    LocalizedTextStorageModel BrandName,
    string BrandInitials,
    LocalizedTextStorageModel Tagline,
    string DefaultCulture,
    IReadOnlyList<string> SupportedCultures,
    string DefaultTheme,
    IReadOnlyList<string> SupportedThemes,
    IReadOnlyList<NavigationItemStorageModel> Navigation,
    IReadOnlyList<FooterLinkStorageModel> FooterLinks,
    IReadOnlyList<RouteDefinitionStorageModel> Routes,
    NotFoundContentStorageModel NotFound)
{
    public AppShellConfiguration ToDomain()
    {
        return new AppShellConfiguration(
            BrandName.ToDomain(),
            BrandInitials,
            Tagline.ToDomain(),
            DefaultCulture,
            SupportedCultures,
            DefaultTheme,
            SupportedThemes,
            Navigation.Select(item => item.ToDomain()).ToArray(),
            FooterLinks.Select(link => link.ToDomain()).ToArray(),
            Routes.Select(route => route.ToDomain()).ToArray(),
            NotFound.ToDomain());
    }

    public static AppShellStorageModel FromDomain(AppShellConfiguration configuration)
    {
        return new AppShellStorageModel(
            LocalizedTextStorageModel.FromDomain(configuration.BrandName),
            configuration.BrandInitials,
            LocalizedTextStorageModel.FromDomain(configuration.Tagline),
            configuration.DefaultCulture,
            configuration.SupportedCultures,
            configuration.DefaultTheme,
            configuration.SupportedThemes,
            configuration.Navigation.Select(NavigationItemStorageModel.FromDomain).ToArray(),
            configuration.FooterLinks.Select(FooterLinkStorageModel.FromDomain).ToArray(),
            configuration.Routes.Select(RouteDefinitionStorageModel.FromDomain).ToArray(),
            NotFoundContentStorageModel.FromDomain(configuration.NotFound));
    }
}

internal sealed record NavigationItemStorageModel(
    string Key,
    LocalizedTextStorageModel Label,
    string Route,
    string Icon,
    int DisplayOrder,
    string Layout,
    bool RequiresAuth,
    bool IsExternal,
    bool OpenInNewTab,
    bool ExactMatch)
{
    public NavigationItem ToDomain()
    {
        return new NavigationItem(
            Key,
            Label.ToDomain(),
            Route,
            Icon,
            DisplayOrder,
            Layout,
            RequiresAuth,
            IsExternal,
            OpenInNewTab,
            ExactMatch);
    }

    public static NavigationItemStorageModel FromDomain(NavigationItem value)
    {
        return new NavigationItemStorageModel(
            value.Key,
            LocalizedTextStorageModel.FromDomain(value.Label),
            value.Route,
            value.Icon,
            value.DisplayOrder,
            value.Layout,
            value.RequiresAuth,
            value.IsExternal,
            value.OpenInNewTab,
            value.ExactMatch);
    }
}

internal sealed record FooterLinkStorageModel(
    string Key,
    LocalizedTextStorageModel Label,
    string Url,
    string Icon,
    string Group,
    int DisplayOrder,
    bool IsExternal,
    bool OpenInNewTab)
{
    public FooterLink ToDomain()
    {
        return new FooterLink(Key, Label.ToDomain(), Url, Icon, Group, DisplayOrder, IsExternal, OpenInNewTab);
    }

    public static FooterLinkStorageModel FromDomain(FooterLink value)
    {
        return new FooterLinkStorageModel(
            value.Key,
            LocalizedTextStorageModel.FromDomain(value.Label),
            value.Url,
            value.Icon,
            value.Group,
            value.DisplayOrder,
            value.IsExternal,
            value.OpenInNewTab);
    }
}

internal sealed record RouteDefinitionStorageModel(
    string Path,
    string Layout,
    LocalizedTextStorageModel Title,
    bool RequiresAuth,
    bool IsDynamic,
    int DisplayOrder)
{
    public RouteDefinition ToDomain()
    {
        return new RouteDefinition(Path, Layout, Title.ToDomain(), RequiresAuth, IsDynamic, DisplayOrder);
    }

    public static RouteDefinitionStorageModel FromDomain(RouteDefinition value)
    {
        return new RouteDefinitionStorageModel(
            value.Path,
            value.Layout,
            LocalizedTextStorageModel.FromDomain(value.Title),
            value.RequiresAuth,
            value.IsDynamic,
            value.DisplayOrder);
    }
}

internal sealed record NotFoundContentStorageModel(
    LocalizedTextStorageModel Title,
    LocalizedTextStorageModel Description,
    LocalizedTextStorageModel HomeCtaLabel,
    string HomeRoute)
{
    public NotFoundContent ToDomain()
    {
        return new NotFoundContent(Title.ToDomain(), Description.ToDomain(), HomeCtaLabel.ToDomain(), HomeRoute);
    }

    public static NotFoundContentStorageModel FromDomain(NotFoundContent value)
    {
        return new NotFoundContentStorageModel(
            LocalizedTextStorageModel.FromDomain(value.Title),
            LocalizedTextStorageModel.FromDomain(value.Description),
            LocalizedTextStorageModel.FromDomain(value.HomeCtaLabel),
            value.HomeRoute);
    }
}
