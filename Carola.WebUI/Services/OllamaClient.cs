using System.Text.Json;
using Carola.BusinessLayer.Abstract;

namespace Carola.WebUI.Services;

public class OllamaClient : IRentalAdvisor
{
    private readonly HttpClient _http;
    private static readonly string[] Tags =
        ["cars", "booking", "documents", "coupon", "clarify", "family", "economy", "comfort", "luggage"];

    public OllamaClient(HttpClient http) => _http = http;

    public async Task<string[]> InterpretAsync(string safeRequest, CancellationToken token)
    {
        const string instruction = """
            You are Carola's rental adviser. Interpret the travel needs in this anonymized request. Answer with a JSON array of relevant tags. First tag: booking (how to reserve), documents (ID, OCR or licence upload), coupon (discount or voucher), clarify (unrelated), or cars (recommendations or filter changes). Only for cars add priorities if relevant: family (children or family trip), economy (lowest cost), comfort (comfort or spacious luxury), luggage (room for bags). Do not invent priorities. Examples:
            "two adults and a child" -> ["cars","family"]
            "cheapest for the whole trip" -> ["cars","economy"]
            "how to upload" -> ["documents"]
            "discount after approval" -> ["coupon"]
            "how to reserve" -> ["booking"]
            "automatic SUV" -> ["cars"]
            """;
        var schema = new { type = "array", minItems = 1, maxItems = 4, items = new { type = "string", @enum = Tags } };
        var result = await AskAsync<string[]>(instruction, safeRequest, schema, token);
        if (result.Length is < 1 or > 4 || result.Any(x => !Tags.Contains(x)))
            throw new JsonException();
        return result.Distinct().ToArray();
    }

    public async Task<int> PickAsync(string[] priorities, IReadOnlyList<RentalOption> options, CancellationToken token)
    {
        const string instruction = """
            Select ONE car number for the given priorities. Return a JSON integer, counting from 1.
            Family or luggage: prefer more boot space and seats. Comfort: prefer modern automatic cars.
            Economy: prefer lower daily price. Balance price and space if there is no preference.
            """;
        var choices = options.Select((car, i) => new { number = i + 1, car });
        var schema = new { type = "integer", @enum = Enumerable.Range(1, options.Count) };
        var input = JsonSerializer.Serialize(new { priorities, choices });
        var choice = await AskAsync<int>(instruction, input, schema, token);
        if (choice < 1 || choice > options.Count) throw new JsonException();
        return choice - 1;
    }

    private async Task<T> AskAsync<T>(string system, string request, object schema, CancellationToken token)
    {
        var payload = new
        {
            model = "qwen3:4b", stream = false, think = false, keep_alive = "10m",
            format = schema,
            options = new { temperature = 0, num_ctx = 2048, num_predict = 48, num_gpu = 0, num_thread = 4 },
            messages = new[] { new { role = "system", content = system }, new { role = "user", content = request } }
        };
        using var response = await _http.PostAsJsonAsync("api/chat", payload, token);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(token);
        if (body.ValueKind != JsonValueKind.Object || !body.TryGetProperty("message", out var message)
            || message.ValueKind != JsonValueKind.Object || !message.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.String || !body.TryGetProperty("done_reason", out var reason)
            || reason.ValueKind != JsonValueKind.String || reason.GetString() != "stop")
            throw new JsonException();
        return JsonSerializer.Deserialize<T>(content.GetString()!) ?? throw new JsonException();
    }
}
