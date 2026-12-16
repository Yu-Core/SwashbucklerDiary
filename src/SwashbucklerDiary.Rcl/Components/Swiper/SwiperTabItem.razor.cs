using Masa.Blazor;
using Masa.Blazor.Core;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class SwiperTabItem : MasaComponentBase
    {
        private bool _isActivated;

        private bool _isRendered;

        [CascadingParameter]
        public SwiperTabItems? TabItems { get; set; }

        [Parameter] public RenderFragment<SwiperTabItemContext>? ChildContent { get; set; }

        public StringNumber? Value { get; set; }

        protected RenderFragment? ComputedChildContent
            => ChildContent?.Invoke(new SwiperTabItemContext(Id));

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

        protected override IEnumerable<string?> BuildComponentClass()
        {
            yield return "swiper-slide";
        }

        private async Task ActivateAsync(bool transition = false)
        {
            if (!_isRendered || _isActivated || TabItems is null || TabItems.ActiveItem != this)
            {
                return;
            }

            if (transition)
            {
                await Task.Delay(250);
            }

            _isActivated = true;
        }
    }
}
