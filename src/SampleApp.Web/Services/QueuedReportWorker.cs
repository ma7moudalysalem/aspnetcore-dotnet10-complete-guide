namespace DotNet10.SampleApp.Web.Services;

public sealed class QueuedReportWorker : BackgroundService
{
    private readonly IBackgroundTaskQueue _queue;
    private readonly JobHistoryStore _history;
    private readonly ILogger<QueuedReportWorker> _logger;

    public QueuedReportWorker(IBackgroundTaskQueue queue, JobHistoryStore history, ILogger<QueuedReportWorker> logger)
    {
        _queue = queue;
        _history = history;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var job = await _queue.DequeueAsync(stoppingToken);
            _logger.LogInformation("Processing report job {JobId} for {Email}", job.Id, job.RequestedByEmail);
            await Task.Delay(300, stoppingToken);
            _history.MarkCompleted(job.Id);
        }
    }
}
