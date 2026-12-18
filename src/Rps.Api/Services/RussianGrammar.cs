namespace Rps.Api.Services;

public static class RussianGrammar
{
    private const string Velars = "гкх";
    private const string Sibilants = "жшщч";

    public static string Agree(string adjective, string noun)
    {
        if (adjective.Length < 3 || noun.Length == 0) return adjective;

        var stem = adjective[..^2];
        var soft = adjective.EndsWith("ий", StringComparison.Ordinal);
        var last = char.ToLowerInvariant(stem[^1]);
        var velar = Velars.Contains(last);
        var sibilant = Sibilants.Contains(last);

        return char.ToLowerInvariant(noun[^1]) switch
        {
            'а' or 'я' => stem + (soft && !velar && !sibilant ? "яя" : "ая"),
            'о' or 'е' => stem + (soft && !velar ? "ее" : "ое"),
            'и' or 'ы' => stem + (soft || velar || sibilant ? "ие" : "ые"),
            _ => adjective
        };
    }
}
