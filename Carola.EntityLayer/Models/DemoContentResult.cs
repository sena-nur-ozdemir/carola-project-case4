namespace Carola.EntityLayer.Models;

public sealed record DemoContentResult(int CarsAdded, int BrandsAdded, int CategoriesAdded,
    int LocationsAdded, int BranchesAdded, int SlidersAdded, int BenefitsAdded, int ImagesFilled);

public sealed record PortfolioImageResult(int SlidersUpdated, int CategoriesUpdated);
