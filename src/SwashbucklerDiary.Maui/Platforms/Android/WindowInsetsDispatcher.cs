using AndroidX.Core.View;
using View = Android.Views.View;

namespace SwashbucklerDiary.Maui
{
#nullable disable
    public sealed class WindowInsetsDispatcher : IDisposable
    {
        private readonly View _view;
        private bool _disposed;
        private Action<View, WindowInsetsCompat>? _insetsChanged;

        public event Action<View, WindowInsetsCompat>? InsetsChanged
        {
            add
            {
                ArgumentNullException.ThrowIfNull(value);
                _insetsChanged += value;
                _view.RequestApplyInsets();
            }
            remove
            {
                ArgumentNullException.ThrowIfNull(value);
                _insetsChanged -= value;
            }
        }

        public WindowInsetsDispatcher(View view)
        {
            ArgumentNullException.ThrowIfNull(view);
            _view = view;
            ViewCompat.SetOnApplyWindowInsetsListener(view, new OnApplyWindowInsetsListener((v, insets) => _insetsChanged?.Invoke(v, insets)));
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            ViewCompat.SetOnApplyWindowInsetsListener(_view, null);
            _insetsChanged = null;
            _disposed = true;
        }

        private sealed class OnApplyWindowInsetsListener(Action<View, WindowInsetsCompat> action) : Java.Lang.Object, IOnApplyWindowInsetsListener
        {
            public WindowInsetsCompat OnApplyWindowInsets(View view, WindowInsetsCompat insets)
            {
                action?.Invoke(view, insets);
                return ViewCompat.OnApplyWindowInsets(view, insets);
            }
        }
    }
}
