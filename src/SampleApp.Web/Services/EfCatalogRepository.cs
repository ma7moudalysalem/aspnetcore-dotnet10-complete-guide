using Microsoft.EntityFrameworkCore;
using DotNet10.SampleApp.Web.Data;
using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public sealed class EfCatalogRepository : ICatalogRepository
{
    private readonly CatalogDbContext _db;

    public EfCatalogRepository(CatalogDbContext db)
    {
        _db = db;
    }

    public IReadOnlyList<CatalogItem> GetAll()
    {
        return _db.CatalogItems
            .AsNoTracking()
            .OrderBy(item => item.Name)
            .Select(Map)
            .ToList();
    }

    public CatalogItem? GetById(int id)
    {
        return _db.CatalogItems
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(Map)
            .SingleOrDefault();
    }

    public CatalogItem Add(CreateCatalogItemInputModel input)
    {
        var record = new CatalogItemRecord
        {
            Name = input.Name.Trim(),
            Description = input.Description.Trim(),
            Category = input.Category.Trim(),
            Price = input.Price,
            IsActive = input.IsActive
        };

        _db.CatalogItems.Add(record);
        _db.SaveChanges();

        return Map(record);
    }

    private static CatalogItem Map(CatalogItemRecord record) => new()
    {
        Id = record.Id,
        Name = record.Name,
        Description = record.Description,
        Category = record.Category,
        Price = record.Price,
        IsActive = record.IsActive
    };
}
