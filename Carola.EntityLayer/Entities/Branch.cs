
namespace Carola.EntityLayer.Entities
{
    public class Branch
    {
        public int BranchId { get; set; }

        public string BranchName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? ImageUrl { get; set; }

        public bool IsAirportBranch { get; set; }
        public bool IsFeatured { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
