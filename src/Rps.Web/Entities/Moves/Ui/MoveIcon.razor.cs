using Microsoft.AspNetCore.Components;
using Rps.Web.Entities.Moves.Lib;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Entities.Moves.Ui;

public partial class MoveIcon
{
    [Parameter, EditorRequired]
    public GameMove Move { get; set; } = null!;

    [Parameter]
    public int Size { get; set; } = 40;

    private MoveGlyph Glyph => MoveGlyph.From(Move.Name);
}
