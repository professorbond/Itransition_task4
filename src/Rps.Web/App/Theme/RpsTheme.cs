using MudBlazor;

namespace Rps.Web.App.Theme;

public static class RpsTheme
{
    private const string Paper = "#F4F1EA";
    private const string Ink = "#1F1D1A";
    private const string Muted = "#6E6A62";
    private const string Line = "#D6D0C2";
    private const string Accent = "#B8432F";

    public static MudTheme Create() => new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = Accent,
            PrimaryContrastText = Paper,
            Secondary = Ink,
            SecondaryContrastText = Paper,
            Tertiary = Ink,
            Dark = Ink,
            Info = Ink,
            Success = Ink,
            Warning = Ink,
            Error = Accent,
            Black = Ink,
            Background = Paper,
            BackgroundGray = Paper,
            Surface = Paper,
            AppbarBackground = Paper,
            AppbarText = Ink,
            DrawerBackground = Paper,
            DrawerText = Ink,
            TextPrimary = Ink,
            TextSecondary = Muted,
            TextDisabled = "#A39E93",
            ActionDefault = Ink,
            ActionDisabled = "#A39E93",
            ActionDisabledBackground = "#E8E3D8",
            LinesDefault = Line,
            LinesInputs = Muted,
            Divider = Line,
            DividerLight = Line,
            TableLines = Line,
            OverlayDark = "rgba(31, 29, 26, 0.35)",
            HoverOpacity = 0.04
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = ["Onest", "system-ui", "sans-serif"],
                LetterSpacing = "0"
            },
            Button = new ButtonTypography
            {
                FontFamily = ["Onest", "system-ui", "sans-serif"],
                TextTransform = "none",
                LetterSpacing = "0"
            }
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "2px"
        },
        Shadows = new Shadow
        {
            Elevation = Enumerable.Repeat("none", 26).ToArray()
        }
    };
}
