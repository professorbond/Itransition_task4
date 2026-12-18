using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using Rps.Domain;

namespace Rps.Ai;

public sealed class AssistantService(GeminiClient gemini)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public Task<string> AskAsync(string question, string language, MoveSet moves, CancellationToken ct)
    {
        var system = BuildSystemPrompt(language, moves);
        return gemini.GenerateTextAsync(system, PromptTemplate.AsData("question", question), temperature: 0.2, ct);
    }

    private static string BuildSystemPrompt(string language, MoveSet moves) =>
        PromptTemplate.Render("assistant", new Dictionary<string, string>
        {
            ["language"] = Languages.DisplayName(language),
            ["count"] = moves.Count.ToString(CultureInfo.InvariantCulture),
            ["winChance"] = $"{moves.Count - 1}/{2 * moves.Count}",
            ["drawChance"] = $"1/{moves.Count}",
            ["rules"] = DescribeRules(moves)
        });

    private static string DescribeRules(MoveSet moves)
    {
        var rules = new RuleBook(moves.Count);
        string Name(int index) => moves.Moves[index].Name;

        var table = Enumerable.Range(0, moves.Count).Select(index => new
        {
            move = Name(index),
            beats = rules.Beaten(index).Select(Name),
            losesTo = rules.Beating(index).Select(Name)
        });

        return JsonSerializer.Serialize(new { order = moves.Names, rules = table }, JsonOptions);
    }
}
