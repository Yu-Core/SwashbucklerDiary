using Microsoft.AspNetCore.Components.WebView.Maui;
using System.Runtime.CompilerServices;

namespace SwashbucklerDiary.Maui
{
    public static class BlazorWebViewAccessor
    {
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "get_AppHostAddress")]
        private static extern string GetAppHostAddress(BlazorWebView blazorWebView);
        public static string AppHostAddress => GetAppHostAddress(null);
    }

    public static class BlazorWebViewHandlerAccessor
    {
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "get_AppOrigin")]
        private static extern string GetAppOrigin(BlazorWebViewHandler blazorWebViewHandler);
        public static string AppOrigin => GetAppOrigin(null);
    }
}
