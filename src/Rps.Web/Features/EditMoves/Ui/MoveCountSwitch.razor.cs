using Microsoft.AspNetCore.Components;

namespace Rps.Web.Features.EditMoves.Ui;

public partial class MoveCountSwitch
{
    [Parameter]
    public int Value { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback<int> ValueChanged { get; set; }

    private Task SelectAsync(int count) => count == Value ? Task.CompletedTask : ValueChanged.InvokeAsync(count);
}
