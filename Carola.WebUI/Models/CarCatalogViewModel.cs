using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;
namespace Carola.WebUI.Models;

public class CarCatalogViewModel
{
    public CarSearchQuery Filter { get; set; } = new();
    public CarSearchResult Result { get; set; } = new(new List<Car>(), 0, 1, 6);
    public List<Brand> Brands { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Branch> Branches { get; set; } = new();
    public string? Error { get; set; }
}
