using Microsoft.AspNetCore.Components;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Features.EditMoves.Ui;

public partial class MoveRow
{
    [Parameter, EditorRequired]
    public GameMove Move { get; set; } = null!;

    [Parameter]
    public int Index { get; set; }

    [Parameter]
    public int Count { get; set; }

    [Parameter]
    public IReadOnlyList<string> Beats { get; set; } = [];

    [Parameter]
    public bool IsDropTarget { get; set; }

    [Parameter]
    public bool IsDragging { get; set; }

    [Parameter]
    public EventCallback<string> OnRename { get; set; }

    [Parameter]
    public EventCallback<int> OnReorder { get; set; }

    [Parameter]
    public EventCallback OnDragStart { get; set; }

    [Parameter]
    public EventCallback OnDragEnter { get; set; }

    [Parameter]
    public EventCallback OnDrop { get; set; }

    [Parameter]
    public EventCallback OnDragEnd { get; set; }

    private string RowClass =>
        $"move-row{(IsDropTarget ? " is-drop-target" : "")}{(IsDragging ? " is-dragging" : "")}";

    private Task HandleDragStart() => OnDragStart.InvokeAsync();

    private Task HandleDragEnter() => OnDragEnter.InvokeAsync();

    private Task HandleDrop() => OnDrop.InvokeAsync();

    private Task HandleDragEnd() => OnDragEnd.InvokeAsync();
}
