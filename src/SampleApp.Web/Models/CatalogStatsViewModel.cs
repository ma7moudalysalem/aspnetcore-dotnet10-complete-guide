namespace DotNet10.SampleApp.Web.Models;

public sealed class CatalogStatsViewModel
{
    public int TotalItems { get; init; }
    public int ActiveItems { get; init; }
    public IReadOnlyList<string> Categories { get; init; } = Array.Empty<string>();
}
