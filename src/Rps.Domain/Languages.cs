namespace Rps.Domain;

public static class Languages
{
    private const string English = "en";
    public const string Russian = "ru";

    public static IReadOnlyList<Language> All { get; } =
    [
        new(Russian, "Russian", "Русский"),
        new(English, "English", "English"),
        new("ar", "Arabic", "العربية"),
        new("hy", "Armenian", "Հայերեն"),
        new("az", "Azerbaijani", "Azərbaycanca"),
        new("be", "Belarusian", "Беларуская"),
        new("bg", "Bulgarian", "Български"),
        new("zh", "Simplified Chinese", "中文"),
        new("hr", "Croatian", "Hrvatski"),
        new("cs", "Czech", "Čeština"),
        new("da", "Danish", "Dansk"),
        new("nl", "Dutch", "Nederlands"),
        new("et", "Estonian", "Eesti"),
        new("fi", "Finnish", "Suomi"),
        new("fr", "French", "Français"),
        new("ka", "Georgian", "ქართული"),
        new("de", "German", "Deutsch"),
        new("el", "Greek", "Ελληνικά"),
        new("he", "Hebrew", "עברית"),
        new("hi", "Hindi", "हिन्दी"),
        new("hu", "Hungarian", "Magyar"),
        new("id", "Indonesian", "Bahasa Indonesia"),
        new("it", "Italian", "Italiano"),
        new("ja", "Japanese", "日本語"),
        new("kk", "Kazakh", "Қазақша"),
        new("ko", "Korean", "한국어"),
        new("ky", "Kyrgyz", "Кыргызча"),
        new("lv", "Latvian", "Latviešu"),
        new("lt", "Lithuanian", "Lietuvių"),
        new("no", "Norwegian", "Norsk"),
        new("fa", "Persian", "فارسی"),
        new("pl", "Polish", "Polski"),
        new("pt", "Portuguese", "Português"),
        new("ro", "Romanian", "Română"),
        new("sr", "Serbian", "Српски"),
        new("sk", "Slovak", "Slovenčina"),
        new("sl", "Slovenian", "Slovenščina"),
        new("es", "Spanish", "Español"),
        new("sv", "Swedish", "Svenska"),
        new("tg", "Tajik", "Тоҷикӣ"),
        new("th", "Thai", "ไทย"),
        new("tr", "Turkish", "Türkçe"),
        new("uk", "Ukrainian", "Українська"),
        new("uz", "Uzbek", "Oʻzbekcha"),
        new("vi", "Vietnamese", "Tiếng Việt")
    ];

    public static IReadOnlyList<string> BuiltIn { get; } = [Russian, English];

    public static bool IsBuiltIn(string code) => BuiltIn.Contains(code);

    public static bool IsKnown(string code) => All.Any(language => language.Code == code);

    public static string ClosestBuiltIn(string? code) =>
        code?.StartsWith(Russian, StringComparison.OrdinalIgnoreCase) == true ? Russian : English;

    public static string DisplayName(string code) =>
        All.FirstOrDefault(language => language.Code == code)?.EnglishName ?? "English";
}
