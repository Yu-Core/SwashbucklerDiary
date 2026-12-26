using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Essentials;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SwashbucklerDiary.Rcl.Components
{
    public class CustomMBottomSheet : MBottomSheet
    {
        private const int HiddenZIndex = -1;
        private int _originalZIndex;

        [Inject]
        protected INavigateController NavigateController { get; set; } = default!;

        [Parameter]
        public EventCallback<bool> OnAfterShowContent { get; set; }

        [Parameter]
        public EventCallback OnBeforeShowContent { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }

        private int ZIndex
        {
            get => GetZIndex(this);
            set => SetZIndex(this, value);
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            AfterShowContent = HandleOnAfterShowContent;
            BeforeShowContent = HandleOnBeforeShowContent;
            NavigateController.AddAboutNavigationAction(HandleAboutNavigationAction);
        }

        protected override ValueTask DisposeAsyncCore()
        {
            NavigateController.RemoveAboutNavigationAction(HandleAboutNavigationAction);
            if (Value)
            {
                NavigateController.RemoveHistoryAction(Close);
            }

            return base.DisposeAsyncCore();
        }

        protected override async Task OnActiveUpdatedAsync(bool firstActive, bool active)
        {
            if (Eager || !firstActive)
            {
                if (active)
                {
                    NavigateController.AddHistoryAction(Close);
                }
                else
                {
                    NavigateController.RemoveHistoryAction(Close);
                }
            }

            if (!firstActive && !active && OnClose.HasDelegate)
            {
                await OnClose.InvokeAsync();
            }

            await base.OnActiveUpdatedAsync(firstActive, active);
        }


        [DynamicDependency("ZIndex", typeof(MDialog))]
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_ZIndex")]
        private static extern int GetZIndex(MDialog mdialog);

        [DynamicDependency("ZIndex", typeof(MDialog))]
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_ZIndex")]
        private static extern void SetZIndex(MDialog mdialog, int value);

        private async Task HandleAboutNavigationAction(NavigationActionContext context)
        {
            await InvokeAsync(async () =>
            {
                if (!IsActive)
                    return;

                if (context.Path == context.CurrentPath)
                {
                    UpdateZIndexWhenPageHidden();
                    return;
                }

                if (context.Path == context.TargetPath)
                {
                    await UpdateZIndexWhenPageVisible();
                }
            });
        }

        private void UpdateZIndexWhenPageHidden()
        {
            if (ZIndex == HiddenZIndex)
                return;

            _originalZIndex = ZIndex;
            ZIndex = HiddenZIndex;
            StateHasChanged();
        }

        private async Task UpdateZIndexWhenPageVisible()
        {
            if (ZIndex != HiddenZIndex)
                return;

            ZIndex = _originalZIndex;
            _originalZIndex = 0;

            await HandleOnBeforeShowContent();
            StateHasChanged();
            await HandleOnAfterShowContent(false);
        }

        private bool Close()
        {
            InvokeAsync(() =>
            {
                RunDirectly(false);
            });

            return true;
        }

        private async Task HandleOnAfterShowContent(bool value)
        {
            if (OnAfterShowContent.HasDelegate)
            {
                await OnAfterShowContent.InvokeAsync(value);
            }
        }

        private async Task HandleOnBeforeShowContent()
        {
            if (OnBeforeShowContent.HasDelegate)
            {
                await OnBeforeShowContent.InvokeAsync();
            }
        }
    }
}
