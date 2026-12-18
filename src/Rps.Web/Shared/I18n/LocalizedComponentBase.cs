using Microsoft.AspNetCore.Components;

namespace Rps.Web.Shared.I18n;

public abstract class LocalizedComponentBase : ComponentBase, IDisposable
{
    [Inject]
    protected Localizer Loc { get; set; } = null!;

    protected override void OnInitialized() => Loc.Changed += HandleLanguageChanged;

    public void Dispose()
    {
        Loc.Changed -= HandleLanguageChanged;
        OnDisposing();
        GC.SuppressFinalize(this);
    }

    protected virtual void OnDisposing()
    {
    }

    private void HandleLanguageChanged() => _ = InvokeAsync(StateHasChanged);
}
