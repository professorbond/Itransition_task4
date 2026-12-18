using Microsoft.AspNetCore.Components;
using Rps.Contracts;
using Rps.Web.Shared.Api;
using Rps.Web.Entities.Rounds.Api;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Pages.Game;

public partial class GamePage
{
    private string? roundId;
    private string? commit;
    private int? pickedIndex;
    private RevealResponse? result;
    private string? errorKey;
    private bool busy;
    private int roundVersion;

    [Inject]
    private GameState State { get; set; } = null!;

    [Inject]
    private IRoundsApi Rounds { get; set; } = null!;

    private GameMove? PlayerMove => pickedIndex is { } index && index < State.Moves.Count ? State.Moves[index] : null;

    private GameMove? ComputerMove => result is { } reveal && reveal.ComputerIndex < State.Moves.Count ? State.Moves[reveal.ComputerIndex] : null;

    protected override async Task OnInitializedAsync()
    {
        State.Changed += HandleMovesChanged;
        await StartRoundAsync();
    }

    protected override void OnDisposing() => State.Changed -= HandleMovesChanged;

    private void HandleMovesChanged() => _ = InvokeAsync(async () =>
    {
        await StartRoundAsync();
        StateHasChanged();
    });

    private async Task StartRoundAsync()
    {
        var version = ++roundVersion;
        roundId = null;
        commit = null;
        pickedIndex = null;
        result = null;
        errorKey = null;

        try
        {
            var round = await Rounds.StartAsync(State.Names);
            if (version != roundVersion) return;
            roundId = round.RoundId;
            commit = round.Commit;
        }
        catch (ApiException)
        {
            if (version == roundVersion) errorKey = "game.error.start";
        }
    }

    private async Task PickAsync(int index)
    {
        if (roundId is null || busy) return;

        busy = true;
        var version = roundVersion;
        try
        {
            var reveal = await Rounds.RevealAsync(roundId, index);
            if (version != roundVersion) return;
            pickedIndex = index;
            result = reveal;
        }
        catch (ApiException)
        {
            await StartRoundAsync();
            errorKey = "game.error.reveal";
        }
        finally
        {
            busy = false;
        }
    }
}
