using Rps.Domain;

namespace Rps.Web.Features.SwitchLanguage.Ui;

public partial class LanguageSwitch
{
    private static readonly Language[] OtherLanguages =
        Languages.All.Where(language => !Languages.IsBuiltIn(language.Code)).ToArray();

    private bool busy;
    private bool failed;

    private string OtherLanguage => Languages.IsBuiltIn(Loc.Language) ? "" : Loc.Language;

    private string? OtherClass => OtherLanguage.Length > 0 ? "selected" : null;

    private string StatusText => busy ? Loc["nav.translating"] : failed ? Loc["nav.translationFailed"] : "";

    private string IsPressed(string language) => language == Loc.Language ? "true" : "false";

    protected override Task OnInitializedAsync() =>
        Loc.PendingLanguage is { } language ? SelectAsync(language) : Task.CompletedTask;

    private async Task SelectAsync(string language)
    {
        if (busy || language.Length == 0) return;

        busy = true;
        failed = false;
        failed = !await Loc.SetLanguageAsync(language);
        busy = false;
    }
}
