using Carola.EntityLayer.Entities;

namespace Carola.EntityLayer.Models;

public record CarSearchResult(List<Car> Cars, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
