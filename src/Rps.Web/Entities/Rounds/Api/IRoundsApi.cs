using Rps.Contracts;

namespace Rps.Web.Entities.Rounds.Api;

public interface IRoundsApi
{
    Task<StartRoundResponse> StartAsync(IReadOnlyList<string> moves, CancellationToken ct = default);

    Task<RevealResponse> RevealAsync(string roundId, int playerIndex, CancellationToken ct = default);
}
