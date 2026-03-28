namespace DotNet10.SampleApp.Web.Models;

public sealed class HomeDashboardViewModel
{
    public int TotalItems { get; init; }
    public int ActiveItems { get; init; }
    public decimal AveragePrice { get; init; }
    public IReadOnlyList<CatalogItem> FeaturedItems { get; init; } = Array.Empty<CatalogItem>();
}
