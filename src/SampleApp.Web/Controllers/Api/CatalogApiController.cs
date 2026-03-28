using Microsoft.AspNetCore.Mvc;
using DotNet10.SampleApp.Web.Models;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.Controllers.Api;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogApiController : ControllerBase
{
    private readonly CatalogService _catalogService;

    public CatalogApiController(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<CatalogItem>> GetAll([FromQuery] string? searchTerm, [FromQuery] string? category)
    {
        return Ok(_catalogService.GetCatalog(searchTerm, category));
    }

    [HttpGet("{id:int}")]
    public ActionResult<CatalogItem> GetById(int id)
    {
        var item = _catalogService.GetById(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public ActionResult<CatalogItem> Create([FromBody] CreateCatalogItemInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var item = _catalogService.Create(input);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
}
