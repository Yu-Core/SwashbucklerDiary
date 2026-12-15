using Android.App;

#nullable disable
namespace SwashbucklerDiary.Maui.Extensions
{
    public static class ActivityExtensions
    {
        public static int PxToDip(this Activity activity, float value)
        {
            float scale = activity.Resources.DisplayMetrics.Density;
            return (int)(value / scale + 0.5f);
        }
    }
}
