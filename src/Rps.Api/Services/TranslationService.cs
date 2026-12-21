using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Rps.Ai;
using Rps.Domain;

namespace Rps.Api.Services;

public sealed class TranslationService(InterfaceTranslator translator, IMemoryCache cache, IWebHostEnvironment environment)
{
    public async Task<IReadOnlyDictionary<string, string>> GetAsync(string language, CancellationToken ct)
    {
        var key = $"translation:{language}";
        if (cache.TryGetValue(key, out IReadOnlyDictionary<string, string>? cached) && cached is not null) return cached;

        var translation = await translator.TranslateAsync(await ReadSourceAsync(ct), language, ct);
        return cache.Set(key, translation);
    }

    private async Task<Dictionary<string, string>> ReadSourceAsync(CancellationToken ct)
    {
        await using var stream = environment.WebRootFileProvider.GetFileInfo($"i18n/{Languages.English}.json").CreateReadStream();
        return await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(stream, cancellationToken: ct) ?? [];
    }
}
