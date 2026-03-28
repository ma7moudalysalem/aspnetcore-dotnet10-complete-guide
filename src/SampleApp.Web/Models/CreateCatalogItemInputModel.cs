using System.ComponentModel.DataAnnotations;

namespace DotNet10.SampleApp.Web.Models;

public sealed class CreateCatalogItemInputModel
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(280, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Category { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
