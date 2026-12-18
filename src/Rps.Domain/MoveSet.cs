using System.Diagnostics.CodeAnalysis;

namespace Rps.Domain;

public sealed class MoveSet
{
    public const int Min = 3;
    public const int Max = 51;
    public const int MaxNameLength = 24;

    private MoveSet(IReadOnlyList<Move> moves) => Moves = moves;

    public IReadOnlyList<Move> Moves { get; }

    public int Count => Moves.Count;

    public IReadOnlyList<string> Names => Moves.Select(move => move.Name).ToArray();

    public static bool IsAllowedCount(int count) => count is >= Min and <= Max && count % 2 == 1;

    public static int ClosestAllowedCount(int count)
    {
        var clamped = Math.Clamp(count, Min, Max);
        return clamped % 2 == 1 ? clamped : clamped + 1;
    }

    public static bool TryCreate(IEnumerable<string> names, [NotNullWhen(true)] out MoveSet? set, out MoveSetError error)
    {
        var moves = names.Select(name => new Move(name.Trim())).ToArray();
        error = Validate(moves);
        set = error == MoveSetError.None ? new MoveSet(moves) : null;
        return set is not null;
    }

    public static MoveSetError Validate(IEnumerable<string> names) =>
        Validate(names.Select(name => new Move(name.Trim())).ToArray());

    private static MoveSetError Validate(IReadOnlyList<Move> moves)
    {
        if (!IsAllowedCount(moves.Count)) return MoveSetError.InvalidCount;
        if (moves.Any(move => move.Name.Length == 0)) return MoveSetError.EmptyName;
        if (moves.Any(move => move.Name.Length > MaxNameLength)) return MoveSetError.NameTooLong;

        var distinct = moves.Select(move => move.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        return distinct == moves.Count ? MoveSetError.None : MoveSetError.Duplicate;
    }
}
