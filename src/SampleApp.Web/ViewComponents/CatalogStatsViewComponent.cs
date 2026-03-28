using Microsoft.AspNetCore.Mvc;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.ViewComponents;

public sealed class CatalogStatsViewComponent : ViewComponent
{
    private readonly CatalogService _catalogService;

    public CatalogStatsViewComponent(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IViewComponentResult Invoke()
    {
        return View(_catalogService.GetStats());
    }
}
