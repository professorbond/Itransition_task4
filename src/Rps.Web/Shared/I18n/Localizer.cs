using System.Globalization;
using System.Net.Http.Json;
using Rps.Domain;

namespace Rps.Web.Shared.I18n;

public sealed class Localizer(HttpClient http)
{
    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> texts = [];

    public string Language { get; private set; } = Languages.Normalize(CultureInfo.CurrentUICulture.Name);

    public event Action? Changed;

    public string this[string key] =>
        texts.TryGetValue(Language, out var table) && table.TryGetValue(key, out var text) ? text : key;

    public async Task InitializeAsync()
    {
        foreach (var language in new[] { Languages.English, Languages.Russian })
            texts[language] = await http.GetFromJsonAsync<Dictionary<string, string>>($"i18n/{language}.json") ?? [];
    }

    public string Format(string key, params object[] args) =>
        string.Format(CultureInfo.InvariantCulture, this[key], args);

    public void SetLanguage(string code)
    {
        var language = Languages.Normalize(code);
        if (language == Language) return;

        Language = language;
        Changed?.Invoke();
    }
}
