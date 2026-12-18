using Microsoft.AspNetCore.Components;
using Rps.Domain;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Widgets.Duel.Ui;

public partial class DuelBoard
{
    [Parameter]
    public GameMove? PlayerMove { get; set; }

    [Parameter]
    public GameMove? ComputerMove { get; set; }

    [Parameter]
    public Outcome? Outcome { get; set; }

    private string ResultKey => $"{PlayerMove?.Id}-{ComputerMove?.Id}-{Outcome}";

    private string Explanation => (Outcome, PlayerMove, ComputerMove) switch
    {
        (Domain.Outcome.Win, { } player, { } computer) => Loc.Format("game.beats", player.Name, computer.Name),
        (Domain.Outcome.Lose, { } player, { } computer) => Loc.Format("game.beats", computer.Name, player.Name),
        (Domain.Outcome.Draw, { } player, _) => Loc.Format("game.same", player.Name),
        _ => ""
    };
}
