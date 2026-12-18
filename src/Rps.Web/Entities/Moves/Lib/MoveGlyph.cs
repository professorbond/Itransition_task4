namespace Rps.Web.Entities.Moves.Lib;

public sealed record MoveGlyph(string Shape, string Initials, bool Accent)
{
    private static readonly string[] Shapes =
    [
        "M24 4a20 20 0 1 0 0 40a20 20 0 1 0 0-40Z",
        "M6 6H42V42H6Z",
        "M24 2L46 24L24 46L2 24Z",
        "M24 3L42 13.5V34.5L24 45L6 34.5V13.5Z",
        "M16 4H32L44 16V32L32 44H16L4 32V16Z",
        "M7 6H41V24C41 34 33 41 24 44C15 41 7 34 7 24Z"
    ];

    public static MoveGlyph From(string name)
    {
        var hash = Hash(name);
        var words = name.Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries);
        var initials = string.Concat(words.Take(2).Select(word => char.ToUpperInvariant(word[0])));

        return new MoveGlyph(Shapes[hash % (uint)Shapes.Length], initials.Length > 0 ? initials : "?", (hash >> 8) % 3 == 0);
    }

    private static uint Hash(string text)
    {
        var hash = 2166136261u;
        foreach (var c in text.Trim().ToLowerInvariant())
        {
            hash ^= c;
            hash *= 16777619u;
        }

        return hash;
    }
}
