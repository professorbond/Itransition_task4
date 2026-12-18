namespace Rps.Domain;

public static class Languages
{
    public const string English = "en";
    public const string Russian = "ru";

    public static string Normalize(string? code) =>
        code?.StartsWith(Russian, StringComparison.OrdinalIgnoreCase) == true ? Russian : English;

    public static string DisplayName(string code) =>
        Normalize(code) == Russian ? "Russian" : "English";
}
