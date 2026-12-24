namespace Carola.EntityLayer.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }

        public DateTime? BirthDate { get; set; }
        public DateTime? DriverLicenseIssueDate { get; set; }
        public string? DriverLicenseClass { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public ICollection<Reservation> Reservations { get; set; }
            = new List<Reservation>();
    }
}
