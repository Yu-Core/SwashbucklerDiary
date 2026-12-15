using AndroidX.Core.View;
using View = Android.Views.View;

namespace SwashbucklerDiary.Maui
{
#nullable disable
    public static class SoftKeyboardAdjustResize
    {
        public static void ApplyInsets(View view, WindowInsetsCompat windowInsets)
        {
            var insets = windowInsets.GetInsets(WindowInsetsCompat.Type.Ime());
            view.SetPadding(0, 0, 0, insets.Bottom);
        }
    }
}