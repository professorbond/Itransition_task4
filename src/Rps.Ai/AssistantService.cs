using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Rps.Domain;

namespace Rps.Ai;

public sealed class AssistantService(GeminiClient gemini)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public Task<string> AskAsync(string question, string language, MoveSet moves, CancellationToken ct)
    {
        var rules = new RuleBook(moves.Count);
        var system = BuildSystemPrompt(language, moves, rules);
        var user = PromptTemplate.AsData("question", question) + DescribeNamedMoves(question, moves, rules);
        return gemini.GenerateTextAsync(system, user, temperature: 0.2, ct);
    }

    private static string BuildSystemPrompt(string language, MoveSet moves, RuleBook rules) =>
        PromptTemplate.Render("assistant", new Dictionary<string, string>
        {
            ["language"] = Languages.DisplayName(language),
            ["count"] = moves.Count.ToString(CultureInfo.InvariantCulture),
            ["winChance"] = $"{(moves.Count - 1) / 2}/{moves.Count}",
            ["drawChance"] = $"1/{moves.Count}",
            ["rules"] = DescribeRules(moves, rules)
        });

    private static string DescribeRules(MoveSet moves, RuleBook rules)
    {
        string Name(int index) => moves.Moves[index].Name;

        var table = Enumerable.Range(0, moves.Count).Select(index => new
        {
            move = Name(index),
            beats = rules.Beaten(index).Select(Name),
            losesTo = rules.Beating(index).Select(Name)
        });

        return JsonSerializer.Serialize(new { order = moves.Names, rules = table }, JsonOptions);
    }

    private static string DescribeNamedMoves(string question, MoveSet moves, RuleBook rules)
    {
        string Name(int index) => moves.Moves[index].Name;
        string List(IEnumerable<int> indexes) => string.Join(", ", indexes.Select(Name));

        var lines = Enumerable.Range(0, moves.Count)
            .Where(index => IsNamed(question, Name(index)))
            .Select(index => $"{Name(index)} beats these moves, they lose to {Name(index)}: {List(rules.Beaten(index))}.\n" +
                $"{Name(index)} loses to these moves, they beat {Name(index)}: {List(rules.Beating(index))}.")
            .ToList();

        return lines.Count == 0 ? "" : $"\n<named>\n{string.Join("\n", lines)}\n</named>";
    }

    private static bool IsNamed(string question, string name)
    {
        var stem = name.Length >= 5 ? name[..^2] : name;
        return Regex.IsMatch(question, $@"(?<!\w){Regex.Escape(stem)}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }
}
