using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Web.Services;

public interface ICatalogRepository
{
    IReadOnlyList<CatalogItem> GetAll();
    CatalogItem? GetById(int id);
    CatalogItem Add(CreateCatalogItemInputModel input);
}
