using Microsoft.JSInterop;

namespace Rps.Web.Shared.Lib;

public sealed class ClipboardService(IJSRuntime js) : IAsyncDisposable
{
    private IJSObjectReference? module;

    public async Task<bool> CopyAsync(string text)
    {
        try
        {
            module ??= await js.InvokeAsync<IJSObjectReference>("import", "./js/clipboard.js");
            return await module.InvokeAsync<bool>("copyText", text);
        }
        catch (JSException)
        {
            return false;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (module is not null) await module.DisposeAsync();
    }
}
