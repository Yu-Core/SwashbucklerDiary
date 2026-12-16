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

            return true;
            //return base.OpenUrl(application, url, options);
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}