using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DotNet10.SampleApp.Web.Models;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.Controllers;

[Authorize(Policy = "CanManageJobs")]
public sealed class OperationsController : Controller
{
    private readonly IBackgroundTaskQueue _queue;
    private readonly JobHistoryStore _history;
    private readonly DashboardCacheService _dashboardCache;
    private readonly IConfiguration _configuration;

    public OperationsController(
        IBackgroundTaskQueue queue,
        JobHistoryStore history,
        DashboardCacheService dashboardCache,
        IConfiguration configuration)
    {
        _queue = queue;
        _history = history;
        _dashboardCache = dashboardCache;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = new OperationsDashboardViewModel
        {
            RecentJobs = _history.RecentJobs,
            TotalProcessed = _history.TotalProcessed,
            RedisConfigured = _configuration.GetValue("Cache:UseRedis", false)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Queue(JobRequestInputModel input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", new OperationsDashboardViewModel
            {
                RecentJobs = _history.RecentJobs,
                TotalProcessed = _history.TotalProcessed,
                RedisConfigured = _configuration.GetValue("Cache:UseRedis", false)
            });
        }

        var job = new JobRecord
        {
            ReportName = input.ReportName,
            RequestedByEmail = input.RequestedByEmail,
            RequestedByUser = User.Identity?.Name ?? "Unknown"
        };

        _history.Add(job);
        await _queue.QueueAsync(job, cancellationToken);
        await _dashboardCache.InvalidateAsync(cancellationToken);
        TempData["QueuedMessage"] = $"Queued report '{input.ReportName}'.";
        return RedirectToAction(nameof(Index));
    }
}
