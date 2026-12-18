namespace Rps.Domain;

public sealed class RuleBook
{
    private readonly int count;
    private readonly int half;

    public RuleBook(int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        this.count = count;
        half = (count - 1) / 2;
    }

    public Outcome Resolve(int player, int computer)
    {
        var distance = Distance(player, computer);
        if (distance == 0) return Outcome.Draw;
        return distance <= half ? Outcome.Win : Outcome.Lose;
    }

    private bool Beats(int attacker, int defender) => Resolve(attacker, defender) == Outcome.Win;

    public IEnumerable<int> Beaten(int move) =>
        Enumerable.Range(0, count).Where(other => Beats(move, other));

    public IEnumerable<int> Beating(int move) =>
        Enumerable.Range(0, count).Where(other => Beats(other, move));

    private int Distance(int player, int computer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(player);
        ArgumentOutOfRangeException.ThrowIfNegative(computer);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(player, count);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(computer, count);
        return (player - computer + count) % count;
    }
}
