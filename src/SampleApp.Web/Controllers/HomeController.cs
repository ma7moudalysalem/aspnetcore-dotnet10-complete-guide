using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DotNet10.SampleApp.Web.Models;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.Controllers;

public class HomeController : Controller
{
    private readonly DashboardCacheService _dashboardCache;

    public HomeController(DashboardCacheService dashboardCache)
    {
        _dashboardCache = dashboardCache;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await _dashboardCache.GetDashboardAsync(cancellationToken);
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
