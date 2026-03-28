namespace DotNet10.SampleApp.Web.Models;

public sealed class JobRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string ReportName { get; init; } = string.Empty;
    public string RequestedByEmail { get; init; } = string.Empty;
    public string RequestedByUser { get; init; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string Status { get; set; } = "Queued";
}
