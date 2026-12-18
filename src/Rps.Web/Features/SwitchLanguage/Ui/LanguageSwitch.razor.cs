using Rps.Domain;

namespace Rps.Web.Features.SwitchLanguage.Ui;

public partial class LanguageSwitch
{
    private static readonly string[] SupportedLanguages = [Languages.Russian, Languages.English];

    private string IsPressed(string language) => language == Loc.Language ? "true" : "false";
}
