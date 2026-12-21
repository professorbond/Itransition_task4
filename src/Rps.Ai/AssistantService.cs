using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Rps.Domain;

namespace Rps.Ai;

public sealed class AssistantService(GeminiClient gemini)
{
    private const string LanguageReminder = "\nWrite \"answer\" in the language of the question above.";
    private const int MaxComparedMoves = 6;
    private const int MaxHistoryTextLength = 1000;
    private const char FirstUnspacedScript = '\u0E00';

    private static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static readonly JsonObject Schema = new()
    {
        ["type"] = "object",
        ["properties"] = new JsonObject
        {
            ["fact"] = new JsonObject { ["type"] = "string" },
            ["questionLanguage"] = new JsonObject { ["type"] = "string" },
            ["answer"] = new JsonObject { ["type"] = "string" }
        },
        ["required"] = new JsonArray("fact", "questionLanguage", "answer"),
        ["propertyOrdering"] = new JsonArray("fact", "questionLanguage", "answer")
    };

    public async Task<string> AskAsync(
        string question, string language, MoveSet moves, IReadOnlyList<ChatTurn> history, CancellationToken ct)
    {
        var rules = new RuleBook(moves.Count);
        var system = BuildSystemPrompt(language, moves, rules);
        var named = DescribeNamedMoves(FindDiscussedMoves(question, history, moves), moves, rules);
        var user = DescribeHistory(history) + named + PromptTemplate.AsData("question", question) + LanguageReminder;
        var reply = await gemini.GenerateJsonAsync(system, user, Schema, temperature: 0.2, ct);
        return ExtractAnswer(reply);
    }

    private static string ExtractAnswer(string reply)
    {
        try
        {
            var answer = JsonSerializer.Deserialize<AssistantReply>(reply, JsonSerializerOptions.Web)?.Answer;
            return string.IsNullOrWhiteSpace(answer) ? throw new GeminiException("Gemini returned an empty answer.") : answer.Trim();
        }
        catch (JsonException)
        {
            throw new GeminiException("Gemini returned an invalid answer.");
        }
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

    private static string DescribeHistory(IReadOnlyList<ChatTurn> history)
    {
        if (history.Count == 0) return "";

        var lines = history.SelectMany(turn => new[] { $"User: {Shorten(turn.Question)}", $"Assistant: {Shorten(turn.Answer)}" });
        return PromptTemplate.AsData("history", string.Join("\n", lines)) + "\n";
    }

    private static string Shorten(string text) =>
        text.Length > MaxHistoryTextLength ? text[..MaxHistoryTextLength] : text;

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

    private static IReadOnlyList<int> FindDiscussedMoves(string question, IReadOnlyList<ChatTurn> history, MoveSet moves)
    {
        var named = FindNamedMoves(question, moves);
        if (named.Count > 0 || history.Count == 0) return named;

        var previous = history[^1];
        var discussed = FindNamedMoves($"{previous.Question} {previous.Answer}", moves);
        return discussed.Count <= MaxComparedMoves ? discussed : FindNamedMoves(previous.Question, moves);
    }

    private static IReadOnlyList<int> FindNamedMoves(string text, MoveSet moves) =>
        Enumerable.Range(0, moves.Count).Where(index => IsNamed(text, moves.Moves[index].Name)).ToArray();

    private static string DescribeNamedMoves(IReadOnlyList<int> named, MoveSet moves, RuleBook rules)
    {
        string Name(int index) => moves.Moves[index].Name;
        string List(IEnumerable<int> indexes) => string.Join(", ", indexes.Select(Name));

        string DescribeDuel(int winner, int loser) =>
            rules.Resolve(winner, loser) == Outcome.Win
                ? $"{Name(winner)} beats {Name(loser)}. {Name(loser)} does not beat {Name(winner)}."
                : DescribeDuel(loser, winner);

        string ListOrNone(IEnumerable<int> indexes)
        {
            var list = indexes.ToList();
            return list.Count > 0 ? List(list) : "none";
        }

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
                .Select(second => DescribeDuel(first, second))));
            lines.Add($"Moves that beat all of {List(named)}: {ListOrNone(named.Select(rules.Beating).Aggregate((all, next) => all.Intersect(next)))}.");
            lines.Add($"Moves that lose to all of {List(named)}: {ListOrNone(named.Select(rules.Beaten).Aggregate((all, next) => all.Intersect(next)))}.");
        }

        return $"<named>\n{string.Join("\n", lines)}\n</named>\n";
    }

    private static bool IsNamed(string text, string name)
    {
        var stem = name.Length >= 5 ? name[..^2] : name;
        var boundary = name[0] < FirstUnspacedScript ? @"(?<!\w)" : "";
        return Regex.IsMatch(text, boundary + Regex.Escape(stem), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private sealed record AssistantReply(string? Answer);
}
