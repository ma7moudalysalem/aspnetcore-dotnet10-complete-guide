using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public sealed class CatalogService
{
    private readonly ICatalogRepository _repository;
    private readonly IMemoryCache _cache;
    private int _catalogVersion;

    public CatalogService(ICatalogRepository repository, IMemoryCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public IReadOnlyList<CatalogItem> GetCatalog(string? searchTerm = null, string? category = null)
    {
        var cacheKey = $"catalog::{_catalogVersion}::{searchTerm?.Trim().ToLowerInvariant()}::{category?.Trim().ToLowerInvariant()}";
        var items = _cache.GetOrCreate(cacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

            IEnumerable<CatalogItem> items = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                items = items.Where(item =>
                    item.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    item.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                items = items.Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase));
            }

            return items.ToList();
        });

        return items!;
    }

    public CatalogItem? GetById(int id) => _repository.GetById(id);

    public CatalogItem Create(CreateCatalogItemInputModel input)
    {
        Validate(input);
        var created = _repository.Add(input);
        _catalogVersion++;
        return created;
    }

    public CatalogStatsViewModel GetStats()
    {
        var items = _repository.GetAll();
        return new CatalogStatsViewModel
        {
            TotalItems = items.Count,
            ActiveItems = items.Count(item => item.IsActive),
            Categories = items.Select(item => item.Category).Distinct().OrderBy(value => value).ToList()
        };
    }

    public IReadOnlyList<string> GetCategories() =>
        _repository.GetAll().Select(item => item.Category).Distinct().OrderBy(value => value).ToList();

    private static void Validate(CreateCatalogItemInputModel input)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
    }
}
