using DocumentFormat.OpenXml.Spreadsheet;
using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SwashbucklerDiary.Rcl.Essentials;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SwashbucklerDiary.Rcl.Components
{
    public class CustomMDialog : MDialog
    {
        private const int HiddenZIndex = -1;
        private int _originalZIndex;

        [Inject]
        protected INavigateController NavigateController { get; set; } = default!;

        [Parameter]
        public bool OnMousedownPreventDefault { get; set; }

        [Parameter]
        public EventCallback<bool> OnAfterShowContent { get; set; }

        [Parameter]
        public EventCallback OnBeforeShowContent { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }

        private ElementReference? OverlayRef => GetOverlayRef(this);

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
            if (firstActive && OnMousedownPreventDefault)
            {
                List<object?> args = [ContentRef, OverlayRef];
                await Js.InvokeVoidAsync("preventDefaultOnmousedown", args);
            }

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

        [DynamicDependency("OverlayRef", typeof(MDialog))]
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_OverlayRef")]
        private static extern ElementReference? GetOverlayRef(MDialog mdialog);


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
