using Rps.Domain;

namespace Rps.Api.Services;

public sealed class Round(MoveSet moves, Commitment commitment)
{
    private int claimed;

    public MoveSet Moves { get; } = moves;

    public Commitment Commitment { get; } = commitment;

    public bool TryClaim() => Interlocked.Exchange(ref claimed, 1) == 0;
}
