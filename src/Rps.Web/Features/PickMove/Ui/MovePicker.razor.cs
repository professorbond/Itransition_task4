using Microsoft.AspNetCore.Components;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Features.PickMove.Ui;

public partial class MovePicker
{
    [Parameter, EditorRequired]
    public IReadOnlyList<GameMove> Moves { get; set; } = [];

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback<int> OnPick { get; set; }
}
