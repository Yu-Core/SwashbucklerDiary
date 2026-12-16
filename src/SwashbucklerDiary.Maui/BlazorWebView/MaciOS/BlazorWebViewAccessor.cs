using Microsoft.AspNetCore.Components.WebView.Maui;
using System.Runtime.CompilerServices;

namespace SwashbucklerDiary.Maui
{
    public static class BlazorWebViewAccessor
    {
        public static string AppHostAddress => GetAppHostAddress(null);
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "get_AppHostAddress")]
        private static extern string GetAppHostAddress(BlazorWebView blazorWebView);
    }

    public static class BlazorWebViewHandlerAccessor
    {
        public static string AppOrigin => GetAppOrigin(null);
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "get_AppOrigin")]
        private static extern string GetAppOrigin(BlazorWebViewHandler blazorWebViewHandler);
    }
}
