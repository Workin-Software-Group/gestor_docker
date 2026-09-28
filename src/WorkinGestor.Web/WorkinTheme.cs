using MudBlazor;

namespace WorkinGestor.Web;

/// <summary>
/// Tema único do Gestor — usado por <c>MainLayout</c> e <c>LoginLayout</c>.
/// As cores são exatamente as que já existiam no projeto (nada novo foi inventado); só a
/// tipografia, os cantos e as sombras mudaram na repaginada visual de 2026-09.
///
/// Antes desta classe existir, cada layout tinha seu próprio <c>MudTheme</c> — o
/// <c>LoginLayout</c> usava o tema padrão do MudBlazor (roxo-azulado genérico), diferente do
/// roxo da marca (#7B1FA2) usado em todo o resto do sistema. Ter um único ponto de definição
/// evita esse tipo de divergência silenciosa.
/// </summary>
public static class WorkinTheme
{
    public static readonly MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#7B1FA2",
            Secondary = "#FF7043",
            Tertiary = "#1EC8A5",
            Success = "#00C853",
            Error = "#F44336",
            Warning = "#FF9800",
            Info = "#2196F3",

            Background = "#F5F3F8",
            Surface = "#FFFFFF",
            AppbarBackground = "#5E35B1",
            AppbarText = "#FFFFFF",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#1A1A1A",
            DrawerIcon = "#1A1A1A",

            TextPrimary = "#1A1A1A",
            TextSecondary = "#6B7280",

            LinesDefault = "rgba(20,10,30,0.09)",
            TableLines = "rgba(20,10,30,0.09)",
            Divider = "rgba(20,10,30,0.09)",
            ActionDefault = "#6B7280",
        },

        PaletteDark = new PaletteDark
        {
            Primary = "#C084FC",
            Secondary = "#FF8A65",
            Tertiary = "#4DD9BB",
            Success = "#69F0AE",
            Error = "#FF6E6E",
            Warning = "#FFB74D",
            Info = "#64B5F6",

            Background = "#121017",
            Surface = "#1E1B26",
            AppbarBackground = "#2E2340",
            AppbarText = "#FFFFFF",
            DrawerBackground = "#1E1B26",
            DrawerText = "#E5E1EA",
            DrawerIcon = "#E5E1EA",

            TextPrimary = "#F0EDF5",
            TextSecondary = "#A9A3B5",

            LinesDefault = "rgba(255,255,255,0.09)",
            TableLines = "rgba(255,255,255,0.09)",
            Divider = "rgba(255,255,255,0.09)",
            ActionDefault = "#A9A3B5",
        },

        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[] { "Inter", "Roboto", "Helvetica", "Arial", "sans-serif" },
            },
            H1 = new H1Typography { FontSize = "2.25rem", FontWeight = "800", LineHeight = "1.15" },
            H2 = new H2Typography { FontSize = "1.75rem", FontWeight = "700", LineHeight = "1.2" },
            H3 = new H3Typography { FontSize = "1.375rem", FontWeight = "700", LineHeight = "1.25" },
            H4 = new H4Typography { FontSize = "1.2rem", FontWeight = "600", LineHeight = "1.3" },
            H5 = new H5Typography { FontSize = "1.05rem", FontWeight = "600", LineHeight = "1.3" },
            H6 = new H6Typography { FontSize = "1rem", FontWeight = "600", LineHeight = "1.35" },
            Subtitle1 = new Subtitle1Typography { FontSize = "0.95rem", FontWeight = "600" },
            Subtitle2 = new Subtitle2Typography { FontSize = "0.85rem", FontWeight = "600" },
            Body1 = new Body1Typography { FontSize = "0.9rem", FontWeight = "400", LineHeight = "1.55" },
            Body2 = new Body2Typography { FontSize = "0.85rem", FontWeight = "400", LineHeight = "1.5" },
            Caption = new CaptionTypography { FontSize = "0.78rem", FontWeight = "400" },
            Overline = new OverlineTypography { FontSize = "0.7rem", FontWeight = "700", LetterSpacing = "0.1em" },
            Button = new ButtonTypography { FontSize = "0.85rem", FontWeight = "600", LetterSpacing = "0.01em" },
        },

        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "10px",
        },
    };
}
