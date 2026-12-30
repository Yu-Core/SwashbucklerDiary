using Gio;
using Microsoft.Extensions.DependencyInjection;
using SwashbucklerDiary.Gtk.Essentials;
using SwashbucklerDiary.Rcl;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Gtk
{
    public class App
    {
        private static readonly string applicationId = Microsoft.Maui.ApplicationModel.AppInfo.PackageName;

        private readonly global::Gtk.Application app;
        private readonly IServiceProvider _serviceProvider;
        private readonly IThemeService _themeService;
        private readonly Masa.Blazor.MasaBlazor _masaBlazor;
        private readonly IAppLifecycle _appLifecycle;

        private global::Gtk.ApplicationWindow? window;
        private WindowLifecycleHelper? windowLifecycleHelper;
        private Gdk.RGBA backgroundColor = default!;

        public App(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            var i18n = _serviceProvider.GetRequiredService<II18nService>();

            app = global::Gtk.Application.New(applicationId, Gio.ApplicationFlags.HandlesCommandLine);

            // Gtk4 not need to set prgname
            //GLib.Functions.SetPrgname(applicationId);
            // Set the human-readable application name for app bar and task list.
            GLib.Functions.SetApplicationName(i18n.T("Swashbuckler Diary"));

            app.OnActivate += HandleActivate;
            app.OnCommandLine += HandleCommandLine;

            _themeService = _serviceProvider.GetRequiredService<IThemeService>();
            _masaBlazor = _serviceProvider.GetRequiredService<Masa.Blazor.MasaBlazor>();
            _appLifecycle = _serviceProvider.GetRequiredService<IAppLifecycle>();

            InitTheme();
            AppActionsHelper.AddMainOptionEntries(app);
        }

        public int Run(string[] args)
        {
            try
            {
                string[] argv = [applicationId, .. args];
                return app.RunWithSynchronizationContext(argv);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return -1;
            }
        }

        private void HandleActivate(Application sender, EventArgs args)
        {
            window = MainWindow.NewWithValue(app, _serviceProvider, backgroundColor);

            windowLifecycleHelper = new WindowLifecycleHelper(window);
            windowLifecycleHelper.Resumed += (s, e) => _appLifecycle.NotifyResumed();
            windowLifecycleHelper.Stopped += (s, e) => _appLifecycle.NotifyStopped();

            ThemeChanged(_themeService.RealTheme);

            window.Present();
        }

        private int HandleCommandLine(Application sender, Application.CommandLineSignalArgs args)
        {
            GLib.VariantDict options = args.CommandLine.GetOptionsDict();
            foreach (var appActionName in AppActionsHelper.AppActionNames)
            {
                if (options.Contains(appActionName))
                {
                    AppActionsHelper.HandleAppActions(appActionName);
                }
            }

            if (options.Contains(GLib.Constants.OPTION_REMAINING))
            {
                Console.WriteLine($"OPTION_REMAINING");
                string[] remainingArg = options.LookupValue(
                    GLib.Constants.OPTION_REMAINING,
                    GLib.VariantType.NewArray(GLib.VariantType.String)
                )?.GetStrv(out _) ?? [];

                AppActivation.LaunchOrActivate(remainingArg);
            }

            if (window is null)
            {
                app.Activate();
            }

            args.CommandLine.Done();
            return -1;
        }

        private void InitTheme()
        {
            var themeInt = Microsoft.Maui.Storage.Preferences.Default.Get<int>(nameof(Setting.Theme), 0);
            var theme = (Theme)themeInt;
            _themeService.SetTheme(theme);

            _themeService.ThemeChanged += ThemeChanged;

            bool dark = _themeService.RealTheme == Shared.Theme.Dark;
            backgroundColor = new Gdk.RGBA();
            backgroundColor.Parse(dark ? ThemeColor.DarkSurface : ThemeColor.LightSurface);
        }

        private void ThemeChanged(Theme theme)
        {
            _masaBlazor.SetTheme(theme == Theme.Dark);
            SetTitleBarColor(theme == Theme.Dark);
        }

        private global::Gtk.CssProvider _cssProvider;

        // Need Window.SetTitlebar(Gtk.HeaderBar.New());
        private void SetTitleBarColor(bool isDark)
        {
            if (window is null) return;

            if (_cssProvider is null)
            {
                _cssProvider = global::Gtk.CssProvider.New();
                global::Gtk.StyleContext.AddProviderForDisplay(
                    window.Display,
                    _cssProvider,
                    600 // GTK_STYLE_PROVIDER_PRIORITY_APPLICATION
                );
            }

            string backgroundColor = isDark ? ThemeColor.DarkSurface : ThemeColor.LightSurface;
            string textColor = isDark ? "#ffffff" : "#000000";
            string css =
                @$"
                    headerbar {{
                        background-color: {backgroundColor};
                        background-image: none;
                        color: {textColor};
                        border-bottom: none;
                    }}
                    headerbar:backdrop {{
                        opacity: 0.8;
                    }}
                  ";

            _cssProvider.LoadFromString(css);
        }
    }
}
