using System.ComponentModel.DataAnnotations;

namespace DotNet10.SampleApp.Web.Models;

public sealed class LoginInputModel
{
    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    public string ReturnUrl { get; set; } = string.Empty;
}
