using System.Text.Json;
using KareemPortfolio.Application.Abstractions;
using KareemPortfolio.Domain.PortfolioIdentity;
using Microsoft.Extensions.Hosting;

namespace KareemPortfolio.Infrastructure.PortfolioIdentity;

public sealed class JsonPortfolioIdentityRepository : IPortfolioIdentityRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonPortfolioIdentityRepository(IHostEnvironment hostEnvironment)
    {
        _filePath = Path.Combine(hostEnvironment.ContentRootPath, "App_Data", "portfolio-identity.json");
    }

    public async Task<PortfolioIdentityProfile> GetAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_filePath))
        {
            var defaultIdentity = PortfolioIdentityDefaults.Create();
            await SaveAsync(defaultIdentity, cancellationToken);
            return defaultIdentity;
        }

        await using var stream = File.OpenRead(_filePath);
        var model = await JsonSerializer.DeserializeAsync<PortfolioIdentityStorageModel>(
            stream,
            JsonOptions,
            cancellationToken);

        return model is null ? PortfolioIdentityDefaults.Create() : model.ToDomain();
    }

    public async Task SaveAsync(PortfolioIdentityProfile identity, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(
            stream,
            PortfolioIdentityStorageModel.FromDomain(identity),
            JsonOptions,
            cancellationToken);
    }
}

internal sealed record PortfolioIdentityStorageModel(
    LocalizedTextStorageModel FullName,
    LocalizedTextStorageModel ProfessionalTitle,
    LocalizedTextStorageModel MainMessage,
    LocalizedTextStorageModel Summary,
    IReadOnlyList<string> AudienceFocus,
    IReadOnlyList<HeroCallToActionStorageModel> CallToActions)
{
    public PortfolioIdentityProfile ToDomain()
    {
        return new PortfolioIdentityProfile(
            FullName.ToDomain(),
            ProfessionalTitle.ToDomain(),
            MainMessage.ToDomain(),
            Summary.ToDomain(),
            AudienceFocus,
            CallToActions.Select(action => action.ToDomain()).ToArray());
    }

    public static PortfolioIdentityStorageModel FromDomain(PortfolioIdentityProfile identity)
    {
        return new PortfolioIdentityStorageModel(
            LocalizedTextStorageModel.FromDomain(identity.FullName),
            LocalizedTextStorageModel.FromDomain(identity.ProfessionalTitle),
            LocalizedTextStorageModel.FromDomain(identity.MainMessage),
            LocalizedTextStorageModel.FromDomain(identity.Summary),
            identity.AudienceFocus,
            identity.CallToActions.Select(HeroCallToActionStorageModel.FromDomain).ToArray());
    }
}

internal sealed record LocalizedTextStorageModel(string En, string Ar)
{
    public LocalizedText ToDomain()
    {
        return new LocalizedText(En, Ar);
    }

    public static LocalizedTextStorageModel FromDomain(LocalizedText value)
    {
        return new LocalizedTextStorageModel(value.En, value.Ar);
    }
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
    {
        return new HeroCallToAction(Key, Label.ToDomain(), Url, DisplayOrder, IsPrimary, OpenInNewTab);
    }

    public static HeroCallToActionStorageModel FromDomain(HeroCallToAction value)
    {
        return new HeroCallToActionStorageModel(
            value.Key,
            LocalizedTextStorageModel.FromDomain(value.Label),
            value.Url,
            value.DisplayOrder,
            value.IsPrimary,
            value.OpenInNewTab);
    }
}
