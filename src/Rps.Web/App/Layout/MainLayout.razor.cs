using Microsoft.AspNetCore.Components;
using MudBlazor;
using Rps.Web.App.Theme;
using Rps.Web.Shared.I18n;

namespace Rps.Web.App.Layout;

public partial class MainLayout : IDisposable
{
    private readonly MudTheme theme = RpsTheme.Create();

    [Inject]
    private Localizer Loc { get; set; } = null!;

    protected override void OnInitialized() => Loc.Changed += HandleLanguageChanged;

    public void Dispose()
    {
        Loc.Changed -= HandleLanguageChanged;
        GC.SuppressFinalize(this);
    }

    private void HandleLanguageChanged() => _ = InvokeAsync(StateHasChanged);
}
