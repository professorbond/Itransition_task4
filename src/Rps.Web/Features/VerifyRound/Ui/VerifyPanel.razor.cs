using Microsoft.AspNetCore.Components;
using Rps.Domain;

namespace Rps.Web.Features.VerifyRound.Ui;

public partial class VerifyPanel
{
    private string hash = "";
    private string key = "";
    private string move = "";
    private bool? matched;

    [Parameter]
    public string? Commit { get; set; }

    [Parameter]
    public string? Key { get; set; }

    [Parameter]
    public string? Move { get; set; }

    private bool CanVerify => hash.Trim().Length > 0 && key.Trim().Length > 0 && move.Length > 0;

    private void ResetResult() => matched = null;

    private void FillFromRound()
    {
        hash = Commit ?? "";
        key = Key ?? "";
        move = Move ?? "";
        matched = null;
    }

    private void Verify() => matched = Commitment.Verify(hash, key, move);
}
