using Microsoft.AspNetCore.Mvc;
using DotNet10.SampleApp.Web.Models;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.Controllers;

public sealed class CatalogController : Controller
{
    private readonly CatalogService _catalogService;

    public CatalogController(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public IActionResult Index(string? searchTerm, string? category)
    {
        var model = new CatalogIndexViewModel
        {
            SearchTerm = searchTerm ?? string.Empty,
            Category = category ?? string.Empty,
            AvailableCategories = _catalogService.GetCategories(),
            Items = _catalogService.GetCatalog(searchTerm, category)
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var item = _catalogService.GetById(id);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateCatalogItemInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateCatalogItemInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var item = _catalogService.Create(input);
        return RedirectToAction(nameof(Details), new { id = item.Id });
    }
}
