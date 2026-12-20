using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Rps.Domain;

namespace Rps.Ai;

public sealed class AssistantService(GeminiClient gemini)
{
    private const int MaxComparedMoves = 6;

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
            ["half"] = ((moves.Count - 1) / 2).ToString(CultureInfo.InvariantCulture),
            ["rules"] = DescribeRules(moves, rules)
        });

    private static string DescribeRules(MoveSet moves, RuleBook rules)
    {
        string Name(int index) => moves.Moves[index].Name;

        var table = Enumerable.Range(0, moves.Count).Select(index => new
        {
            move = Name(index),
            beats = rules.Beaten(index).Select(Name),
            beatenBy = rules.Beating(index).Select(Name)
        });

        return JsonSerializer.Serialize(new { order = moves.Names, rules = table }, JsonOptions);
    }

    private static string DescribeNamedMoves(string question, MoveSet moves, RuleBook rules)
    {
        string Name(int index) => moves.Moves[index].Name;
        string List(IEnumerable<int> indexes) => string.Join(", ", indexes.Select(Name));

        string ListOrNone(IEnumerable<int> indexes)
        {
            var list = indexes.ToList();
            return list.Count > 0 ? List(list) : "none";
        }

        var named = Enumerable.Range(0, moves.Count).Where(index => IsNamed(question, Name(index))).ToList();
        if (named.Count == 0) return "";

        var lines = named
            .SelectMany(index => new[]
            {
                $"{Name(index)} beats these moves, they lose to {Name(index)}: {List(rules.Beaten(index))}.",
                $"{Name(index)} loses to these moves, they beat {Name(index)}: {List(rules.Beating(index))}."
            })
            .ToList();

        if (named.Count is > 1 and <= MaxComparedMoves)
        {
            lines.AddRange(named.SelectMany((first, position) => named.Skip(position + 1)
                .Select(second => $"{Name(first)} against {Name(second)}: {Name(Winner(rules, first, second))} wins.")));
            lines.Add($"Moves that beat all of {List(named)}: {ListOrNone(named.Select(rules.Beating).Aggregate((all, next) => all.Intersect(next)))}.");
            lines.Add($"Moves that lose to all of {List(named)}: {ListOrNone(named.Select(rules.Beaten).Aggregate((all, next) => all.Intersect(next)))}.");
        }

        return $"\n<named>\n{string.Join("\n", lines)}\n</named>";
    }

    private static int Winner(RuleBook rules, int first, int second) =>
        rules.Resolve(first, second) == Outcome.Win ? first : second;

    private static bool IsNamed(string question, string name)
    {
        var stem = name.Length >= 5 ? name[..^2] : name;
        return Regex.IsMatch(question, $@"(?<!\w){Regex.Escape(stem)}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }
}
