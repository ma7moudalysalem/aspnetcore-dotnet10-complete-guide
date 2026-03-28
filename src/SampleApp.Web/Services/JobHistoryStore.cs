using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public sealed class JobHistoryStore
{
    private readonly Lock _gate = new();
    private readonly List<JobRecord> _jobs = [];

    public IReadOnlyList<JobRecord> RecentJobs
    {
        get
        {
            lock (_gate)
            {
                return _jobs.OrderByDescending(job => job.CreatedAtUtc).Take(10).ToList();
            }
        }
    }

    public int TotalProcessed { get; private set; }

    public void Add(JobRecord job)
    {
        lock (_gate)
        {
            _jobs.Add(job);
        }
    }

    public void MarkCompleted(Guid id)
    {
        lock (_gate)
        {
            var job = _jobs.SingleOrDefault(entry => entry.Id == id);
            if (job is null)
            {
                return;
            }

            job.Status = "Completed";
            job.CompletedAtUtc = DateTimeOffset.UtcNow;
            TotalProcessed++;
        }
    }
}
