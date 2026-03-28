using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public sealed class DiagnosticsStore
{
    private readonly Lock _gate = new();
    private readonly Queue<DiagnosticEvent> _events = new();

    public IReadOnlyList<DiagnosticEvent> RecentEvents
    {
        get
        {
            lock (_gate)
            {
                return _events.Reverse().ToList();
            }
        }
    }

    public void Record(string category, string message, string severity = "Information")
    {
        lock (_gate)
        {
            _events.Enqueue(new DiagnosticEvent
            {
                Category = category,
                Message = message,
                Severity = severity
            });

            while (_events.Count > 50)
            {
                _events.Dequeue();
            }
        }
    }
}
