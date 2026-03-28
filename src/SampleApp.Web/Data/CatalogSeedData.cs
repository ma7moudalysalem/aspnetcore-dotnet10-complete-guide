namespace DotNet10.SampleApp.Web.Data;

public static class CatalogSeedData
{
    public static void Initialize(CatalogDbContext db)
    {
        if (db.CatalogItems.Any())
        {
            return;
        }

        db.CatalogItems.AddRange(
            new CatalogItemRecord
            {
                Name = "Team Dashboard",
                Description = "Server-rendered operational dashboard with filters, alerts, and summary metrics.",
                Category = "MVC",
                Price = 149m,
                IsActive = true
            },
            new CatalogItemRecord
            {
                Name = "Catalog API",
                Description = "JSON-first endpoint package used by mobile and SPA clients.",
                Category = "API",
                Price = 99m,
                IsActive = true
            },
            new CatalogItemRecord
            {
                Name = "Observability Pack",
                Description = "Readiness checks, request timings, and logging hooks for support teams.",
                Category = "Operations",
                Price = 189m,
                IsActive = false
            },
            new CatalogItemRecord
            {
                Name = "Testing Starter",
                Description = "A service-layer testing baseline with xUnit and repository-driven seams.",
                Category = "Testing",
                Price = 129m,
                IsActive = true
            });

        db.SaveChanges();
    }
}
