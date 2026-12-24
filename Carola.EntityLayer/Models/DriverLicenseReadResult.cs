namespace Carola.EntityLayer.Models;

public sealed record DriverLicenseReadResult(string FirstName, string LastName, DateTime BirthDate,
    DateTime DriverLicenseIssueDate, string DriverLicenseClass);
