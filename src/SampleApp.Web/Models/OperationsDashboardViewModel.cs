namespace DotNet10.SampleApp.Web.Models;

public sealed class OperationsDashboardViewModel
{
    public IReadOnlyList<JobRecord> RecentJobs { get; init; } = Array.Empty<JobRecord>();
    public int TotalProcessed { get; init; }
    public bool RedisConfigured { get; init; }
}
