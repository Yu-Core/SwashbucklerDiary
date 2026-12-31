using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class SwiperTabItems : MyComponentBase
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

        [Parameter]
        public bool Eager { get; set; }

        public ElementReference Ref { get; set; }

        public SwiperTabItem? ActiveItem
            => ChildTabItems.ElementAtOrDefault(Value.ToInt32());

        private List<SwiperTabItem> ChildTabItems { get; } = [];

        [JSInvokable]
        public async Task UpdateValue(int value)
        {
            if (Value == value) return;

            Value = value;
            _previousValue = value;
            if (ValueChanged.HasDelegate)
            {
                await ValueChanged.InvokeAsync(value);
            }

            await InvokeAsync(StateHasChanged);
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

            if (_previousValue != Value)
            {
                _previousValue = Value;
                if (jsModule is null) return;
                await jsModule.SlideToAsync(Ref, Value.ToInt32());
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (!IsDisposed && firstRender)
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

        private void HandleRTLChanged(object? sender, EventArgs e)
        {
            InvokeAsync(async () =>
            {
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

            jsModule ??= new(JS);
            _dotNetObjectReference ??= DotNetObjectReference.Create<object>(this);

            await jsModule.Init(_dotNetObjectReference, Ref, options);
        }
    }
}
