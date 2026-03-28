using Microsoft.AspNetCore.Razor.TagHelpers;

namespace DotNet10.SampleApp.Web.TagHelpers;

[HtmlTargetElement("status-badge")]
public sealed class StatusBadgeTagHelper : TagHelper
{
    public bool IsActive { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.Attributes.SetAttribute("class", $"status-badge {(IsActive ? "active" : "inactive")}");
        output.Content.SetContent(IsActive ? "Active" : "Inactive");
    }
}
