using Android.App;
using AndroidX.Core.View;
using SwashbucklerDiary.Maui.Extensions;
using Insets = AndroidX.Core.Graphics.Insets;
using View = Android.Views.View;
using WebView = Android.Webkit.WebView;

namespace SwashbucklerDiary.Maui
{
#nullable disable
    public sealed class AndroidSafeArea : IDisposable
    {
        private readonly WeakReference<Activity> _activityRef;
        private readonly WeakReference<WebView> _webViewRef;
        private readonly WindowInsetsDispatcher _insetsDispatcher;
        private bool _disposed;

        public AndroidSafeArea(WebView webView)
        {
            ArgumentNullException.ThrowIfNull(webView);
            if (webView.Context is not MainActivity activity)
                throw new ArgumentException("The WebView context must be MainActivity.", nameof(webView));

            _webViewRef = new WeakReference<WebView>(webView);
            _activityRef = new WeakReference<Activity>(activity);
            _insetsDispatcher = activity.WindowInsetsDispatcher;
            _insetsDispatcher.InsetsChanged += SetSafeArea;
        }

        private void SetSafeArea(View view, WindowInsetsCompat insets)
        {
            Insets systemBarInsets = insets.GetInsets(WindowInsetsCompat.Type.SystemBars());
            Insets imeInsets = insets.GetInsets(WindowInsetsCompat.Type.Ime());

            SetSafeAreaCss(
                systemBarInsets.Top,
                imeInsets.Bottom > 0 ? 0 : systemBarInsets.Bottom,
                systemBarInsets.Left,
                systemBarInsets.Right
            );
        }

        private void SetSafeAreaCss(int top, int bottom, int left, int right)
        {
            if (!_activityRef.TryGetTarget(out Activity activity))
                return;

            if (!_webViewRef.TryGetTarget(out WebView webView))
                return;

            string js = $@"
                document.documentElement.style.setProperty('--safe-area-inset-top','{activity.PxToDip(top)}px');
                document.documentElement.style.setProperty('--safe-area-inset-bottom','{activity.PxToDip(bottom)}px');                
                document.documentElement.style.setProperty('--safe-area-inset-left','{activity.PxToDip(left)}px');
                document.documentElement.style.setProperty('--safe-area-inset-right','{activity.PxToDip(right)}px');
            ";

            webView.EvaluateJavascript(js, null);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _insetsDispatcher.InsetsChanged -= SetSafeArea;
            _disposed = true;
        }
    }
}