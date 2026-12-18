using Rps.Contracts;
using Rps.Web.Shared.Api;

namespace Rps.Web.Entities.Moves.Api;

public sealed class MovesApi(HttpClient http) : IMovesApi
{
    public async Task<IReadOnlyList<string>> SuggestAsync(IReadOnlyList<string> existing, int count, string language, CancellationToken ct = default)
    {
        var response = await HttpJson.PostAsync<SuggestMovesResponse>(http, "api/moves/suggest", new SuggestMovesRequest(existing, count, language), ct);
        return response.Names;
    }
}
