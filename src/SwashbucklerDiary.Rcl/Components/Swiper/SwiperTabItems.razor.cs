using Masa.Blazor;
using Masa.Blazor.Core;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class SwiperTabItems : MasaComponentBase
    {
        private StringNumber _previousValue = 0;

        private bool _isRendered;

        private int _registeredTabItemsIndex;

        private DotNetObjectReference<object>? _dotNetObjectReference;

        private SwiperJsModule? jsModule;

        [Inject]
        private MasaBlazor MasaBlazor { get; set; } = default!;

        [Parameter]
        public StringNumber Value { get; set; } = 0;

        [Parameter]
        public EventCallback<StringNumber> ValueChanged { get; set; }

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public Dictionary<string, object>? Options { get; set; }

        [Parameter]
        public bool Pagination { get; set; }

        public SwiperTabItem? ActiveItem
            => ChildTabItems.ElementAtOrDefault(Value.ToInt32());

        private List<SwiperTabItem> ChildTabItems { get; } = [];

        [JSInvokable]
        public async Task UpdateValue(int value)
        {
            Value = value;
            _previousValue = value;
            if (ValueChanged.HasDelegate)
            {
                await ValueChanged.InvokeAsync(value);
            }
        }

        public void RegisterTabItem(SwiperTabItem tabItem)
        {
            tabItem.Value ??= _registeredTabItemsIndex++;

            if (ChildTabItems.Any(item => item.Value != null && item.Value.Equals(tabItem.Value))) return;

            ChildTabItems.Add(tabItem);
        }

        public void UnregisterTabItem(SwiperTabItem tabItem)
        {
            ChildTabItems.Remove(tabItem);
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            MasaBlazor.RTLChanged += HandleRTLChanged;
        }

        protected override async Task OnParametersSetAsync()
        {
            await base.OnParametersSetAsync();

            await SlideToAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                _isRendered = true;
                await InitSwiperAsync();
            }
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            await base.DisposeAsyncCore();

            MasaBlazor.RTLChanged -= HandleRTLChanged;
            _dotNetObjectReference?.Dispose();
            await jsModule.TryDisposeAsync();
        }

        protected override IEnumerable<string?> BuildComponentClass()
        {
            yield return "swiper";
        }

        protected override IEnumerable<string?> BuildComponentStyle()
        {
            return base.BuildComponentStyle().Concat(
                StyleBuilder.Create()
                .AddIf("direction", "rtl", MasaBlazor.RTL)
                .GenerateCssStyles()
            );
        }

        private void HandleRTLChanged(object? sender, EventArgs e)
        {
            InvokeAsync(async () =>
            {
                StateHasChanged();
                await Task.Delay(100);
                await InitSwiperAsync();
            });
        }

        private async Task InitSwiperAsync()
        {
            if (!_isRendered)
            {
                return;
            }

            var options = new Dictionary<string, object>()
            {
                ["observer"] = true,
                ["observeParents"] = true,
                ["observeSlideChildren"] = true,
                ["simulateTouch"] = false,
                ["initialSlide"] = Value.ToInt32(),
                ["resistanceRatio"] = 0.7,
                ["speed"] = 250,
            };

            if (Pagination)
            {
                options["pagination"] = new Dictionary<string, object>()
                {
                    ["el"] = ".swiper-pagination",
                    ["clickable"] = true,
                    //["dynamicBullets"] = true,
                };
            }

            if (Options is not null)
            {
                options = options.DeepMerge(Options);
            }

            jsModule ??= new(Js);
            _dotNetObjectReference ??= DotNetObjectReference.Create<object>(this);

            await jsModule.Init(_dotNetObjectReference, Ref, options);
        }

        private async Task SlideToAsync()
        {
            if (jsModule is null || _previousValue == Value)
            {
                return;
            }

            _previousValue = Value;

            await jsModule.SlideToAsync(Ref, Value.ToInt32());
        }
    }
}
