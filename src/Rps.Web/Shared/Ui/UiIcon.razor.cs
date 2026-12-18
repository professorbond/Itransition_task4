using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace Rps.Web.Shared.Ui;

public partial class UiIcon
{
    [Parameter, EditorRequired]
    public UiIconName Name { get; set; }

    [Parameter]
    public int Size { get; set; } = 18;

    private string PathData => Name switch
    {
        UiIconName.Grip => "M9 6h.01M15 6h.01M9 12h.01M15 12h.01M9 18h.01M15 18h.01",
        UiIconName.ArrowUp => "M12 19V5M6 11l6-6 6 6",
        UiIconName.ArrowDown => "M12 5v14M18 13l-6 6-6-6",
        UiIconName.Copy => "M9 9h11v11H9zM5 15H4V4h11v1",
        UiIconName.Check => "M5 12.5l4.5 4.5L19 7.5",
        UiIconName.Send => "M4 12h15M13 6l6 6-6 6",
        UiIconName.Reset => "M4 12a8 8 0 1 0 2.4-5.7M4 4v5h5",
        UiIconName.Minus => "M5 12h14",
        UiIconName.Plus => "M12 5v14M5 12h14",
        _ => ""
    };

    private string StrokeWidth => (Name == UiIconName.Grip ? 3.2 : 1.6).ToString(CultureInfo.InvariantCulture);
}
