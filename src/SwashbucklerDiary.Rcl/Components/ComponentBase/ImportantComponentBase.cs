using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;

namespace SwashbucklerDiary.Rcl.Components
{
    public abstract class ImportantComponentBase : MyComponentBase
    {
        private string? previousPath;

        protected string? thisPagePath;

        [Inject]
        protected IStaticWebAssets StaticWebAssets { get; set; } = default!;

        [Inject]
        protected IPlatformIntegration PlatformIntegration { get; set; } = default!;

        protected bool IsThisPage => thisPagePath is null || thisPagePath == NavigationManager.GetAbsolutePath();

        protected override void OnInitialized()
        {
            base.OnInitialized();

            ReadSettings();
            previousPath = thisPagePath = NavigationManager.GetAbsolutePath();
            NavigationManager.LocationChanged += NavigationManagerOnLocationChanged;
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            await base.DisposeAsyncCore();

            NavigationManager.LocationChanged -= NavigationManagerOnLocationChanged;
        }

        protected virtual async Task NavigateToBack()
        {
            await JS.HistoryBack();
        }

        protected virtual void ReadSettings()
        {
        }

        protected virtual Task OnResume()
        {
            ReadSettings();

            return Task.CompletedTask;
        }

        protected virtual void NavigationManagerOnLocationChanged(object? sender, LocationChangedEventArgs e)
        {
            var currentPath = NavigationManager.GetAbsolutePath();
            if (previousPath == currentPath)
            {
                return;
            }

            previousPath = currentPath;
            if (thisPagePath == currentPath)
            {
                _ = InvokeAsync(async () =>
                {
                    await OnResume();
                    StateHasChanged();
                });
            }
        }
    }
}
