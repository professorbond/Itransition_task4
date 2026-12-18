using Microsoft.AspNetCore.Components;
using Rps.Web.Shared.Lib;

namespace Rps.Web.Shared.Ui;

public partial class CopyButton
{
    private static readonly TimeSpan FeedbackDuration = TimeSpan.FromSeconds(1.6);

    private CopyState state;
    private CancellationTokenSource? feedback;

    private enum CopyState
    {
        Idle,
        Copied,
        Failed
    }

    [Inject]
    private ClipboardService Clipboard { get; set; } = null!;

    [Parameter, EditorRequired]
    public string Text { get; set; } = "";

    [Parameter, EditorRequired]
    public string Label { get; set; } = "";

    private string StateKey => state switch
    {
        CopyState.Copied => "fair.copied",
        CopyState.Failed => "fair.copyFailed",
        _ => "fair.copy"
    };

    private string AccessibleLabel => $"{Loc[StateKey]}: {Label}";

    private async Task CopyAsync()
    {
        state = await Clipboard.CopyAsync(Text) ? CopyState.Copied : CopyState.Failed;
        StateHasChanged();

        if (feedback is not null) await feedback.CancelAsync();
        feedback = new CancellationTokenSource();
        try
        {
            await Task.Delay(FeedbackDuration, feedback.Token);
            state = CopyState.Idle;
        }
        catch (TaskCanceledException)
        {
        }
    }

    protected override void OnDisposing()
    {
        feedback?.Cancel();
        feedback?.Dispose();
    }
}
