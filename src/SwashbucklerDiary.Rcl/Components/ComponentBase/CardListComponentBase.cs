using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Components
{
    public abstract class CardListComponentBase<T> : ImportantComponentBase where T : BaseModel, new()
    {
        protected bool showSort;
        protected string? sortKey;
        protected Dictionary<string, SortOption<T>> sortOptions = [];
        protected List<EntryListItem> menuItems = [];

        protected Dictionary<string, object> menuActivatorAttributes = [];

        protected Virtualize<T>? virtualize;

        [Inject]
        protected BreakpointService BreakpointService { get; set; } = default!;

        [Parameter]
        public Func<ItemsProviderRequest, List<SortOption<T>>, ValueTask<ItemsProviderResult<T>>>? ItemsProvider { get; set; }

        [Parameter]
        public EventCallback OnRefreshData { get; set; }

        public List<SortOption<T>> SortOptionList => GetSortOptionList();

        protected virtual bool ShowMenu { get; set; }

        protected virtual T SelectedItem { get; set; } = new();

        protected IEnumerable<string> SortKeys => sortOptions.Keys;

        public void OpenSortDialog()
        {
            showSort = true;
            InvokeAsync(StateHasChanged);
        }

        public async Task RefreshDataAsync()
        {
            if (virtualize is null) return;

            await InvokeAsync(async () =>
            {
                await virtualize.RefreshDataAsync();
                StateHasChanged();
            });
        }

        public async Task InternalRefreshDataAsync()
        {
            if (virtualize is null) return;

            await virtualize.RefreshDataAsync();
            StateHasChanged();
            if (OnRefreshData.HasDelegate)
            {
                await OnRefreshData.InvokeAsync();
            }
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            BreakpointService.BreakpointChanged += HandleBreakpointChange;
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            await base.DisposeAsyncCore();

            BreakpointService.BreakpointChanged -= HandleBreakpointChange;
        }

        protected async Task OpenMenu((T value, Dictionary<string, object> activatorAttributes) args)
        {
            ShowMenu = false;
            await Task.Delay(16);

            SelectedItem = args.value;
            menuActivatorAttributes = args.activatorAttributes;
            ShowMenu = true;
        }

        protected virtual ValueTask<ItemsProviderResult<T>> LoadItemsAsync(ItemsProviderRequest request)
        {
            if (ItemsProvider is null)
            {
                return ValueTask.FromResult(new ItemsProviderResult<T>([], 0));
            }

            var sortOptionlist = GetSortOptionList();
            return ItemsProvider.Invoke(request, sortOptionlist);
        }

        protected virtual List<SortOption<T>> GetSortOptionList()
        {
            var sortOption = sortOptions.TryGetValue(sortKey ?? string.Empty, out var sortOption2) ? sortOption2 : sortOptions.First().Value;
            return [sortOption];
        }

        private void HandleBreakpointChange(object? sender, MyBreakpointChangedEventArgs e)
        {
            if (!e.XsChanged || !e.SmChanged)
            {
                return;
            }

            InvokeAsync(StateHasChanged);
        }
    }
}
