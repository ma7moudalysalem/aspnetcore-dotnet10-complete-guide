using System.ComponentModel.DataAnnotations;

namespace DotNet10.SampleApp.Web.Models;

public sealed class JobRequestInputModel
{
    [Required]
    [StringLength(80, MinimumLength = 4)]
    public string ReportName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string RequestedByEmail { get; set; } = string.Empty;
}
