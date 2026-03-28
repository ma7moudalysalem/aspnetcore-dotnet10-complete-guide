using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public sealed class DashboardCacheService
{
    private const string Key = "dashboard-summary";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IDistributedCache _cache;
    private readonly CatalogService _catalogService;

    public DashboardCacheService(IDistributedCache cache, CatalogService catalogService)
    {
        _cache = cache;
        _catalogService = catalogService;
    }

    public async Task<HomeDashboardViewModel> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var json = await _cache.GetStringAsync(Key, cancellationToken);
        if (!string.IsNullOrWhiteSpace(json))
        {
            var cached = JsonSerializer.Deserialize<HomeDashboardViewModel>(json, JsonOptions);
            if (cached is not null)
            {
                return cached;
            }
        }

        var items = _catalogService.GetCatalog();
        var model = new HomeDashboardViewModel
        {
            TotalItems = items.Count,
            ActiveItems = items.Count(item => item.IsActive),
            AveragePrice = items.Count == 0 ? 0m : items.Average(item => item.Price),
            FeaturedItems = items.Take(3).ToList()
        };

        await _cache.SetStringAsync(
            Key,
            JsonSerializer.Serialize(model, JsonOptions),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) },
            cancellationToken);

        return model;
    }

    public Task InvalidateAsync(CancellationToken cancellationToken = default) =>
        _cache.RemoveAsync(Key, cancellationToken);
}
