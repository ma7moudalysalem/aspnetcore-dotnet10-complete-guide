using System.Threading.Channels;
using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public interface IBackgroundTaskQueue
{
    ValueTask QueueAsync(JobRecord job, CancellationToken cancellationToken = default);
    ValueTask<JobRecord> DequeueAsync(CancellationToken cancellationToken);
}

public sealed class BackgroundTaskQueue : IBackgroundTaskQueue
{
    private readonly Channel<JobRecord> _channel = Channel.CreateUnbounded<JobRecord>();

    public ValueTask QueueAsync(JobRecord job, CancellationToken cancellationToken = default) =>
        _channel.Writer.WriteAsync(job, cancellationToken);

    public ValueTask<JobRecord> DequeueAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAsync(cancellationToken);
}
