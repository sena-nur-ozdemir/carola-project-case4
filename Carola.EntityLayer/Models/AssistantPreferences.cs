namespace Carola.EntityLayer.Models;

// Only rental filters are retained between turns. No messages or customer fields.
public class AssistantPreferences
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Category { get; set; }
    public string? City { get; set; }
    public string? Branch { get; set; }
    public bool Airport { get; set; }
    public string? Fuel { get; set; }
    public string? Transmission { get; set; }
    public int? Seats { get; set; }
    public decimal? Budget { get; set; }
    public bool TotalBudget { get; set; }
    public DateTime? Pickup { get; set; }
    public DateTime? Return { get; set; }
    public int? Days { get; set; }
    public string[] Priorities { get; set; } = [];
}
