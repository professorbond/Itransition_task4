using System.Text.Json;
using System.Text.Json.Nodes;
using Rps.Domain;

namespace Rps.Ai;

public sealed class AiNameGenerator(GeminiClient gemini)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly JsonObject Schema = new()
    {
        ["type"] = "object",
        ["properties"] = new JsonObject
        {
            ["names"] = new JsonObject
            {
                ["type"] = "array",
                ["items"] = new JsonObject { ["type"] = "string" }
            }
        },
        ["required"] = new JsonArray("names")
    };

    public async Task<IReadOnlyList<string>> GenerateAsync(
        IReadOnlyCollection<string> existing, int count, string language, CancellationToken ct)
    {
        if (!gemini.IsConfigured) return [];

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(Timeout);

        try
        {
            var system = PromptTemplate.Render("names", new Dictionary<string, string>
            {
                ["count"] = count.ToString(),
                ["language"] = Languages.DisplayName(language)
            });
            var user = PromptTemplate.AsData("existing", string.Join(", ", existing));

            var answer = await gemini.GenerateJsonAsync(system, user, Schema, temperature: 1.0, timeout.Token);
            var reply = JsonSerializer.Deserialize<NamesReply>(answer, JsonOptions);
            return reply?.Names?.Select(name => name.Trim()).ToList() ?? [];
        }
        catch (Exception ex) when (ex is GeminiException or JsonException || ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            return [];
        }
    }

    private sealed record NamesReply(List<string>? Names);
}
