namespace Carola.BusinessLayer.Abstract;

public interface IRentalAdvisor
{
    Task<string[]> InterpretAsync(string safeRequest, CancellationToken token);
    Task<int> PickAsync(string[] priorities, IReadOnlyList<RentalOption> options, CancellationToken token);
}

// Modele yalnızca öneri için gereken araç özellikleri gönderilir.
public record RentalOption(decimal Price, int Seats, int BootLitres, bool Automatic, int Year);
