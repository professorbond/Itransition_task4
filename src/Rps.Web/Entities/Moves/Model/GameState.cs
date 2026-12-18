using Rps.Domain;
using Rps.Web.Entities.Moves.Api;
using Rps.Web.Shared.Api;
using Rps.Web.Shared.I18n;

namespace Rps.Web.Entities.Moves.Model;

public sealed class GameState
{
    private static readonly string[] StandardKeys = ["rock", "paper", "scissors"];

    private readonly Localizer loc;
    private readonly IMovesApi movesApi;

    public GameState(Localizer loc, IMovesApi movesApi)
    {
        this.loc = loc;
        this.movesApi = movesApi;
        Moves = CreateDefaults();
        loc.Changed += () => _ = RelocalizeAsync();
    }

    public event Action? Changed;

    public IReadOnlyList<GameMove> Moves { get; private set; }

    public IReadOnlyList<string> Names => Moves.Select(move => move.Name).ToArray();

    public void Replace(IEnumerable<GameMove> moves)
    {
        Moves = moves.ToArray();
        Changed?.Invoke();
    }

    public IReadOnlyList<GameMove> CreateDefaults() =>
        StandardKeys.Select(key => GameMove.Create(loc[$"move.{key}"], key)).ToArray();

    private async Task RelocalizeAsync()
    {
        var moves = Moves.Select(Translate).ToList();
        var generated = Enumerable.Range(0, moves.Count).Where(index => moves[index].IsGenerated).ToArray();

        if (generated.Length > 0)
        {
            var kept = moves.Where(move => !move.IsGenerated).Select(move => move.Name).ToArray();
            try
            {
                var names = await movesApi.SuggestAsync(kept, generated.Length, loc.Language);
                for (var i = 0; i < generated.Length && i < names.Count; i++)
                    moves[generated[i]] = moves[generated[i]] with { Name = names[i] };
            }
            catch (ApiException)
            {
            }
        }

        if (MoveSet.Validate(moves.Select(move => move.Name)) == MoveSetError.None) Replace(moves);
    }

    private GameMove Translate(GameMove move) =>
        move is { StandardKey: { } key, Renamed: false } ? move with { Name = loc[$"move.{key}"] } : move;
}
