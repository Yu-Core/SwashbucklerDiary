using Masa.Blazor;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class SwiperTabItem : MyComponentBase
    {
        private bool _isRendered;

        [CascadingParameter]
        public SwiperTabItems? TabItems { get; set; }

        [Parameter]
        public string? Id { get; set; }

        [Parameter] public RenderFragment<SwiperTabItemContext>? ChildContent { get; set; }

        public StringNumber? Value { get; set; }

        protected RenderFragment? ComputedChildContent
            => ChildContent?.Invoke(new SwiperTabItemContext(Id));

        protected bool IsBooted { get; private set; }

        protected bool IsEager
            => TabItems?.Eager ?? false;

        protected override void OnInitialized()
        {
            base.OnInitialized();

            Id ??= $"swiper-slide-{Guid.NewGuid():N}";
            TabItems?.RegisterTabItem(this);
        }

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

            await ActivateAsync(true);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                _isRendered = true;
                await ActivateAsync();
                StateHasChanged();
            }
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            await base.DisposeAsyncCore();

            TabItems?.UnregisterTabItem(this);
        }

        private async Task ActivateAsync(bool transition = false)
        {
            if (IsEager || !_isRendered || IsBooted || TabItems is null || TabItems.ActiveItem != this)
            {
                return;
            }

            if (transition)
            {
                await Task.Delay(250);
            }

            IsBooted = true;
        }
    }
}
