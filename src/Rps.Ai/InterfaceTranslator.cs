using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Rps.Domain;

namespace Rps.Ai;

public sealed partial class InterfaceTranslator(GeminiClient gemini)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static readonly JsonObject Schema = new()
    {
        ["type"] = "object",
        ["additionalProperties"] = new JsonObject { ["type"] = "string" }
    };

    public async Task<IReadOnlyDictionary<string, string>> TranslateAsync(
        IReadOnlyDictionary<string, string> texts, string language, CancellationToken ct)
    {
        var system = PromptTemplate.Render("translate", new Dictionary<string, string>
        {
            ["language"] = Languages.DisplayName(language)
        });

        var answer = await gemini.GenerateJsonAsync(system, JsonSerializer.Serialize(texts, JsonOptions), Schema, temperature: 0.2, ct);
        var translated = Parse(answer);
        if (!texts.Keys.Any(translated.ContainsKey)) throw new GeminiException("Gemini returned an empty translation.");

        return texts.ToDictionary(
            text => text.Key,
            text => translated.TryGetValue(text.Key, out var value) && IsUsable(text.Value, value) ? value : text.Value);
    }

    private static Dictionary<string, string> Parse(string answer)
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(answer) ?? [];
        }
        catch (JsonException)
        {
            throw new GeminiException("Gemini returned an invalid translation.");
        }
    }

    private static bool IsUsable(string source, string translation) =>
        !string.IsNullOrWhiteSpace(translation) && Placeholders(source).SetEquals(Placeholders(translation));

    private static HashSet<string> Placeholders(string text) =>
        Braces().Matches(text).Select(match => match.Value).ToHashSet();

    [GeneratedRegex(@"\{\d+\}|[{}]")]
    private static partial Regex Braces();
}
