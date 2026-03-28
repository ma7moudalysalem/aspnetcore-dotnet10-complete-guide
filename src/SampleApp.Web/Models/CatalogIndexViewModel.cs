namespace DotNet10.SampleApp.Web.Models;

public sealed class CatalogIndexViewModel
{
    public string SearchTerm { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public IReadOnlyList<string> AvailableCategories { get; init; } = Array.Empty<string>();
    public IReadOnlyList<CatalogItem> Items { get; init; } = Array.Empty<CatalogItem>();
}
