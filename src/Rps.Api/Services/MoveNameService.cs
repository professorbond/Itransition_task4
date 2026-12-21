using System.Globalization;
using Rps.Ai;
using Rps.Domain;

namespace Rps.Api.Services;

public sealed class MoveNameService(AiNameGenerator ai, RandomNameGenerator random)
{
    public async Task<IReadOnlyList<string>> SuggestAsync(
        IReadOnlyCollection<string> existing, int count, string language, CancellationToken ct)
    {
        var taken = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
        var names = new List<string>(count);

        foreach (var name in await ai.GenerateAsync(existing, count, language, ct))
        {
            if (names.Count < count && IsValid(name) && taken.Add(name)) names.Add(name);
        }

        names.AddRange(random.Generate(count - names.Count, taken, language));
        return names;
    }

    private static bool IsValid(string name) =>
        name.Length is > 0 and <= MoveSet.MaxNameLength && name.All(IsNameCharacter);

    private static bool IsNameCharacter(char c) =>
        char.IsLetter(c) || c is ' ' or '-' ||
        char.GetUnicodeCategory(c) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark;
}
