using Microsoft.AspNetCore.Components.WebView.Maui;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SwashbucklerDiary.Maui
{
    public static class BlazorWebViewAccessor
    {
        public static string AppHostAddress => GetAppHostAddress(null);

        [DynamicDependency("AppHostAddress", typeof(BlazorWebView))]
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "get_AppHostAddress")]
        private static extern string GetAppHostAddress(BlazorWebView blazorWebView);
    }

    public static class BlazorWebViewHandlerAccessor
    {
        public static string AppOrigin => GetAppOrigin(null);

        [DynamicDependency("AppOrigin", typeof(BlazorWebViewHandler))]
        [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "get_AppOrigin")]
        private static extern string GetAppOrigin(BlazorWebViewHandler blazorWebViewHandler);
    }
}
