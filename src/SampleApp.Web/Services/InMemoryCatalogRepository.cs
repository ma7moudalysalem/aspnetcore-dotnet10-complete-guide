using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public sealed class InMemoryCatalogRepository : ICatalogRepository
{
    private readonly List<CatalogItem> _items =
    [
        new CatalogItem
        {
            Id = 1,
            Name = "Team Dashboard",
            Description = "Server-rendered operational dashboard with filters, alerts, and summary metrics.",
            Category = "MVC",
            Price = 149m,
            IsActive = true
        },
        new CatalogItem
        {
            Id = 2,
            Name = "Catalog API",
            Description = "JSON-first endpoint package used by mobile and SPA clients.",
            Category = "API",
            Price = 99m,
            IsActive = true
        },
        new CatalogItem
        {
            Id = 3,
            Name = "Observability Pack",
            Description = "Readiness checks, request timings, and logging hooks for support teams.",
            Category = "Operations",
            Price = 189m,
            IsActive = false
        },
        new CatalogItem
        {
            Id = 4,
            Name = "Testing Starter",
            Description = "A service-layer testing baseline with xUnit and repository-driven seams.",
            Category = "Testing",
            Price = 129m,
            IsActive = true
        }
    ];

    private readonly Lock _gate = new();

    public IReadOnlyList<CatalogItem> GetAll()
    {
        lock (_gate)
        {
            return _items.OrderBy(item => item.Name).ToList();
        }
    }

    public CatalogItem? GetById(int id)
    {
        lock (_gate)
        {
            return _items.SingleOrDefault(item => item.Id == id);
        }
    }

    public CatalogItem Add(CreateCatalogItemInputModel input)
    {
        lock (_gate)
        {
            var item = new CatalogItem
            {
                Id = _items.Count == 0 ? 1 : _items.Max(existing => existing.Id) + 1,
                Name = input.Name.Trim(),
                Description = input.Description.Trim(),
                Category = input.Category.Trim(),
                Price = input.Price,
                IsActive = input.IsActive
            };

            _items.Add(item);
            return item;
        }
    }
}
