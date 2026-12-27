using Carola.EntityLayer.Entities;
using Carola.EntityLayer.Models;

namespace Carola.BusinessLayer.Abstract;

public interface IAssistantService
{
    Task<AssistantReply> TAskAsync(string message, AssistantPreferences filters, CancellationToken token);
}

public record AssistantReply(string Message, List<Car> Cars);

public class AssistantInputException(string message) : InvalidOperationException(message);
