using Microsoft.AspNetCore.Components;

namespace Rps.Web.Widgets.Fairness.Ui;

public partial class FairnessTable
{
    [Parameter]
    public string? Commit { get; set; }

    [Parameter]
    public string? Key { get; set; }

    [Parameter]
    public string? Move { get; set; }
}
