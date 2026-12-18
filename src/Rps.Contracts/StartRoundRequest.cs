namespace Rps.Contracts;

public sealed record StartRoundRequest(IReadOnlyList<string> Moves);
