using System.ComponentModel.DataAnnotations;

namespace DotNet10.SampleApp.Web.Models;

public sealed class CatalogItem
{
    public int Id { get; init; }

    [Required]
    [StringLength(80)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(280)]
    public string Description { get; init; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; init; }

    public bool IsActive { get; init; }
}
