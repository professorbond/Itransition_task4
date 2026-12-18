using Microsoft.AspNetCore.Components;
using Rps.Domain;

namespace Rps.Web.Features.EditMoves.Ui;

public partial class MoveCounter
{
    private int draft;

    [Parameter]
    public int Value { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback<int> ValueChanged { get; set; }

    protected override void OnParametersSet() => draft = Value;

    private Task ApplyDraftAsync() => ChangeAsync(draft);

    private async Task ChangeAsync(int count)
    {
        var target = MoveSet.ClosestAllowedCount(count);
        draft = target;
        if (target != Value) await ValueChanged.InvokeAsync(target);
        draft = Value;
    }
}
