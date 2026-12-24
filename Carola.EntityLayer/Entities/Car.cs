namespace Carola.EntityLayer.Entities
{
    public class Car
    {
        public int CarId { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public string Model { get; set; } = string.Empty;
        public int ModelYear { get; set; }
        public string PlateNumber { get; set; } = string.Empty;

        public decimal DailyPrice { get; set; }
        public int SeatCount { get; set; }
        public int LuggageCapacity { get; set; }
        public int Mileage { get; set; }

        public string FuelType { get; set; } = string.Empty;
        public string TransmissionType { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsUnderMaintenance { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
