namespace Carola.EntityLayer.Models;

// Internal business command. Identity fields must originate from server-side OCR,
// never from a public form bound directly to this type.
public sealed record ReservationRequest(
    int CarId, DateTime PickupDate, DateTime ReturnDate,
    string FirstName, string LastName, string Email, string? Phone,
    DateTime BirthDate, DateTime DriverLicenseIssueDate, string DriverLicenseClass)
{
    public decimal? ExpectedDailyPrice { get; init; }
}
