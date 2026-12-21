using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Rps.Domain;
using Rps.Web.Shared.Lib;

namespace Rps.Web.Shared.I18n;

public sealed class Localizer(HttpClient http, BrowserStorage storage)
{
    private const string StorageKey = "language";

    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> texts = [];

    public string Language { get; private set; } = Languages.ClosestBuiltIn(CultureInfo.CurrentUICulture.Name);

    public string? PendingLanguage { get; private set; }

    public event Action? Changed;

    public string this[string key] =>
        texts.TryGetValue(Language, out var table) && table.TryGetValue(key, out var text) ? text : key;

    public async Task InitializeAsync()
    {
        foreach (var language in Languages.BuiltIn)
            texts[language] = await http.GetFromJsonAsync<Dictionary<string, string>>($"i18n/{language}.json") ?? [];

        var saved = await storage.ReadAsync(StorageKey);
        if (saved is null || !Languages.IsKnown(saved)) return;

        if (Languages.IsBuiltIn(saved)) Language = saved;
        else PendingLanguage = saved;
    }

    public string Format(string key, params object[] args) =>
        string.Format(CultureInfo.InvariantCulture, this[key], args);

    public async Task<bool> SetLanguageAsync(string language)
    {
        PendingLanguage = null;
        if (!texts.ContainsKey(language) && !await LoadTranslationAsync(language)) return false;

        await storage.WriteAsync(StorageKey, language);
        if (language == Language) return true;

        Language = language;
        Changed?.Invoke();
        return true;
    }

    private async Task<bool> LoadTranslationAsync(string language)
    {
        try
        {
            var table = await http.GetFromJsonAsync<Dictionary<string, string>>($"api/translations/{language}");
            if (table is null) return false;

            texts[language] = table;
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException)
        {
            return false;
        }
    }
}
