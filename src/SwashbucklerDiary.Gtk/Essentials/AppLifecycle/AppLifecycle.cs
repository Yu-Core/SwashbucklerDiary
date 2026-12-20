using SwashbucklerDiary.Rcl.Essentials;
using Application = Gtk.Application;

namespace SwashbucklerDiary.Gtk.Essentials
{
    public class AppLifecycle : Rcl.Essentials.AppLifecycle
    {
        private static IAppLifecycle? defaultImplementation;

        public static IAppLifecycle Default
            => defaultImplementation ??= new AppLifecycle();

        public override void QuitApp(bool directly = false)
        {
            Application.GetDefault()?.Quit();
        }
    }
}
