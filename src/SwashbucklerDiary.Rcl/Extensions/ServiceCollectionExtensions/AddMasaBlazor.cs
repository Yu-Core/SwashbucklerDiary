using Masa.Blazor;
using Masa.Blazor.Presets;

namespace SwashbucklerDiary.Rcl.Extensions
{
    public static partial class ServiceCollectionExtensions
    {
        public static void ConfigMasaBlazorOptions(MasaBlazorOptions options)
        {
            options.Defaults = new Dictionary<string, IDictionary<string, object?>?>()
            {
                {
                    PopupComponents.SNACKBAR, new Dictionary<string, object?>()
                    {
                        { nameof(PEnqueuedSnackbars.Text), true },
                        { nameof(PEnqueuedSnackbars.Elevation), new StringNumber(2) },
                        { nameof(PEnqueuedSnackbars.Position), SnackPosition.TopCenter }
                    }
                },
                {
                    nameof(MBottomSheet), new Dictionary<string, object?>()
                    {
                        { nameof(MBottomSheet.Eager), true }
                    }
                },
                {
                    nameof(MList), new Dictionary<string, object?>()
                    {
                        { nameof(MList.Slim), true }
                    }
                }
            };
            options.ConfigureTheme(theme =>
            {
                // Light Theme
                theme.Themes.Light.Primary = "#6750a4";
                theme.Themes.Light.OnPrimary = "#ffffff";
                theme.Themes.Light.UserDefined["primary-container"] = new("#EADDFF", "#4F378B");
                theme.Themes.Light.UserDefined["primary-fixed"] = new("#EADDFF", "#21005D");
                theme.Themes.Light.Secondary = "#625b71";
                theme.Themes.Light.OnSecondary = "#ffffff";
                theme.Themes.Light.UserDefined["secondary-container"] = new("#e8def8", "#4A4458");
                theme.Themes.Light.Accent = "#7D5260";
                theme.Themes.Light.OnAccent = "#ffffff";
                theme.Themes.Light.UserDefined["tertiary"] = new("#7D5260", "#ffffff");
                theme.Themes.Light.UserDefined["tertiary-container"] = new("#FFD8E4", "#633B48");
                theme.Themes.Light.Error = "#ba1a1a";
                theme.Themes.Light.OnError = "#ffffff";
                // Info, OnInfo, Success, OnSuccess, Warning, OnWarning – 未定义，保留 null
                theme.Themes.Light.Surface = ThemeColor.LightSurface;
                theme.Themes.Light.OnSurface = "#1c1b1e";
                theme.Themes.Light.InverseSurface = "#313033";
                theme.Themes.Light.InverseOnSurface = "#f4eff4";
                theme.Themes.Light.InversePrimary = "#cfbcff";
                // 扩展表面颜色（SurfaceDim, SurfaceContainer 等）未提供，暂为 null

                // Dark Theme
                theme.Themes.Dark.Primary = "#D0BCFF";
                theme.Themes.Dark.OnPrimary = "#381e72";
                theme.Themes.Dark.UserDefined["primary-container"] = new("#4f378a", "#eaddff");
                theme.Themes.Dark.UserDefined["primary-fixed"] = new("#EADDFF", "#21005D");
                theme.Themes.Dark.Secondary = "#cbc2dc";
                theme.Themes.Dark.OnSecondary = "#332d41";
                theme.Themes.Dark.UserDefined["secondary-container"] = new("#4a4458", "#e8def8");
                theme.Themes.Dark.Accent = "#efb8c8";
                theme.Themes.Dark.OnAccent = "#492532";
                theme.Themes.Dark.UserDefined["tertiary"] = new("#efb8c8", "#492532");
                theme.Themes.Dark.UserDefined["tertiary-container"] = new("#633b48", "#FFD8E4");
                theme.Themes.Dark.Error = "#ffb4ab";
                theme.Themes.Dark.OnError = "#690005";
                theme.Themes.Dark.Surface = ThemeColor.DarkSurface;
                theme.Themes.Dark.OnSurface = "#e6e1e6";
                theme.Themes.Dark.InverseSurface = "#e6e1e6";
                theme.Themes.Dark.InverseOnSurface = "#313033";
                theme.Themes.Dark.InversePrimary = "#6750a4";
            });
            options.ConfigureIcons("MaterialSymbols", new MaterialSymbolsAliases());
        }
    }
}
