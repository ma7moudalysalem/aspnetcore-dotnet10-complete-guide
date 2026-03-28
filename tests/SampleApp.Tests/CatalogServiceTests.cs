using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;
using DotNet10.SampleApp.Web.Models;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Tests;

public sealed class CatalogServiceTests
{
    private readonly CatalogService _service;

    public CatalogServiceTests()
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        _service = new CatalogService(new InMemoryCatalogRepository(), cache);
    }

    [Fact]
    public void GetCatalog_WithSearchTerm_ReturnsFilteredItems()
    {
        var results = _service.GetCatalog(searchTerm: "api");

        Assert.Single(results);
        Assert.Equal("Catalog API", results[0].Name);
    }

    [Fact]
    public void Create_WithValidInput_AddsItem()
    {
        var created = _service.Create(new CreateCatalogItemInputModel
        {
            Name = "Validation Workshop",
            Description = "Walkthrough of data annotation and API validation flows.",
            Category = "Validation",
            Price = 79m,
            IsActive = true
        });

        Assert.True(created.Id > 0);
        Assert.Equal("Validation Workshop", created.Name);
        Assert.Contains(_service.GetCatalog(category: "Validation"), item => item.Id == created.Id);
    }

    [Fact]
    public void Create_WithInvalidInput_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => _service.Create(new CreateCatalogItemInputModel
        {
            Name = "No",
            Description = "Short",
            Category = string.Empty,
            Price = 0m
        }));
    }
}
