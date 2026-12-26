using Foundation;
using SwashbucklerDiary.Maui.Essentials;
using UIKit;

namespace SwashbucklerDiary.Maui
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        public override bool OpenUrl(UIApplication application, NSUrl url, NSDictionary options)
        {
            AppActivation.LaunchOrActivate(url);

            return base.OpenUrl(application, url, options) || true;
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}