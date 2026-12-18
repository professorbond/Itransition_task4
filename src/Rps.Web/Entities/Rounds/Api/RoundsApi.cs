using Rps.Contracts;
using Rps.Web.Shared.Api;

namespace Rps.Web.Entities.Rounds.Api;

public sealed class RoundsApi(HttpClient http) : IRoundsApi
{
    public Task<StartRoundResponse> StartAsync(IReadOnlyList<string> moves, CancellationToken ct = default) =>
        HttpJson.PostAsync<StartRoundResponse>(http, "api/rounds", new StartRoundRequest(moves), ct);

    public Task<RevealResponse> RevealAsync(string roundId, int playerIndex, CancellationToken ct = default) =>
        HttpJson.PostAsync<RevealResponse>(http, $"api/rounds/{Uri.EscapeDataString(roundId)}/reveal", new RevealRequest(playerIndex), ct);
}
