using Microsoft.Extensions.Caching.Memory;

namespace Rps.Api.Services;

public sealed class RoundStore(IMemoryCache cache)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    public string Add(Round round)
    {
        var id = Guid.NewGuid().ToString("N");
        cache.Set(Key(id), round, Lifetime);
        return id;
    }

    public Round? Take(string id)
    {
        if (!cache.TryGetValue<Round>(Key(id), out var round) || round is null || !round.TryClaim()) return null;
        cache.Remove(Key(id));
        return round;
    }

    private static string Key(string id) => $"round:{id}";
}
