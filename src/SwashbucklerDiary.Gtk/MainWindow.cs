using Microsoft.AspNetCore.Components.WebView;
using Microsoft.AspNetCore.Components.WebView.Gtk;
using Microsoft.Extensions.DependencyInjection;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Hybird.Extensions;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Gtk
{
    [GObject.Subclass<global::Gtk.ApplicationWindow>]
    public partial class MainWindow
    {
        private Gdk.RGBA _backgroundColor;
        private RouteMatcher _routeMatcher;
        private BlazorWebView blazorWebView;
        private IAppLifecycle _appLifecycle;

        public static MainWindow NewWithValue(
            global::Gtk.Application application,
            IServiceProvider serviceProvider,
            Gdk.RGBA backgroundColor)
        {
            var applicationwindowHandle = global::Gtk.Internal.ApplicationWindow.New(application.Handle.DangerousGetHandle());
            var mainWindow = CreateInstance(applicationwindowHandle);

            mainWindow.SetDefaultSize(1024, 768);
            mainWindow.SetTitlebar(global::Gtk.HeaderBar.New());

            mainWindow.OnDestroy += (o, e) =>
            {
                application.Quit();
            };

            mainWindow._backgroundColor = backgroundColor;
            mainWindow._routeMatcher = serviceProvider.GetRequiredService<RouteMatcher>();
            mainWindow._appLifecycle = serviceProvider.GetRequiredService<IAppLifecycle>();

            mainWindow.blazorWebView = BlazorWebView.NewWithProperties([]);
            mainWindow.blazorWebView.HostPage = Path.Combine("wwwroot", "index.html");
            mainWindow.blazorWebView.Services = serviceProvider;
            mainWindow.blazorWebView.RootComponents.Add<Routes>("#app");

            mainWindow.blazorWebView.BlazorWebViewInitializing += mainWindow.BlazorWebViewInitializing;
            mainWindow.blazorWebView.BlazorWebViewInitialized += mainWindow.BlazorWebViewInitialized;

            mainWindow.SetChild(mainWindow.blazorWebView);

            return mainWindow;
        }

        private static MainWindow CreateInstance(IntPtr ptr)
        {
            var handle = new global::Gtk.Internal.ApplicationWindowHandle(ptr);
            var obj = new MainWindow(handle);

            GObject.Internal.InstanceCache.AddToggleRef(obj);
            GObject.Internal.Object.RefSink(ptr);
            GObject.Internal.Object.Unref(ptr);

            return obj;
        }

        private void BlazorWebViewInitialized(object? sender, BlazorWebViewInitializedEventArgs e)
        {
            e.WebView.SetBackgroundColor(_backgroundColor);
            var settings = e.WebView.GetSettings();
            settings.MediaPlaybackRequiresUserGesture = false;
            e.WebView.SetSettings(settings);
        }

        private void BlazorWebViewInitializing(object? sender, BlazorWebViewInitializingEventArgs e)
        {
            HandleAppActivation();
        }

        private void HandleAppActivation()
        {
            // Welcome Page
            bool firstSetLanguage = Microsoft.Maui.Storage.Preferences.Default.Get<bool>(nameof(Setting.FirstSetLanguage), false);
            bool firstAgree = Microsoft.Maui.Storage.Preferences.Default.Get<bool>(nameof(Setting.FirstAgree), false);
            if (!firstSetLanguage || !firstAgree)
            {
                blazorWebView.StartPath = "/welcome";
                _appLifecycle.ActivationArguments = null;
                return;
            }

            var args = _appLifecycle.ActivationArguments;
            // Quick Record
            if (args is null || args.Data is null || args.Kind == AppActivationKind.Launch)
            {
                var quickRecord = Microsoft.Maui.Storage.Preferences.Default.Get<bool>(nameof(Setting.QuickRecord), false);
                if (quickRecord)
                {
                    args = _appLifecycle.ActivationArguments = new()
                    {
                        Kind = AppActivationKind.Scheme,
                        Data = $"{SchemeConstants.SwashbucklerDiary}://write"
                    };
                }
            }

            // App lock
            string appLockNumberPassword = Microsoft.Maui.Storage.Preferences.Default.Get<string>(nameof(Setting.AppLockNumberPassword), string.Empty);
            string appLockPatternPassword = Microsoft.Maui.Storage.Preferences.Default.Get<string>(nameof(Setting.AppLockPatternPassword), string.Empty);
            bool useAppLock = !string.IsNullOrEmpty(appLockNumberPassword)
                || !string.IsNullOrEmpty(appLockPatternPassword);
            if (useAppLock)
            {
                blazorWebView.StartPath = "/appLock";
                return;
            }

            if (args is null || args.Data is null)
            {
                return;
            }

            switch (args.Kind)
            {
                case AppActivationKind.Scheme:
                    HandleScheme(args);
                    break;
            }
        }

        private void HandleScheme(ActivationArguments args)
        {
            string? uriString = args.Data as string;
            if (_routeMatcher.CheckUrlScheme(uriString, out var path))
            {
                blazorWebView.StartPath = path;
            }

            _appLifecycle.ActivationArguments = null;
        }
    }
}
