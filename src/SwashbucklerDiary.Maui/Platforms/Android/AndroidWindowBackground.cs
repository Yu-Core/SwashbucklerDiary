using SwashbucklerDiary.Rcl;

namespace SwashbucklerDiary.Maui
{
    public static class AndroidWindowBackground
    {
        static readonly Android.Graphics.Color lightColor = Android.Graphics.Color.ParseColor(ThemeColor.LightSurface);

        static readonly Android.Graphics.Color darkColor = Android.Graphics.Color.ParseColor(ThemeColor.DarkSurface);

        public static void SetBackgroundColor(Shared.Theme theme)
        {
            var color = theme == Shared.Theme.Dark ? darkColor : lightColor;
            var decorView = Platform.CurrentActivity?.Window?.DecorView;
            decorView?.SetBackgroundColor(color);
        }
    }
}
