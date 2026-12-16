using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class MultiSizeMenu : DialogComponentBase
    {
        private CustomMBottomSheet? customMBottomSheet;

        private MMenu? mMenu;

        private List<EntryListItem> previousEntryListItems = [];

        private List<EntryListItem> internalEntryListItems = [];

        protected Dictionary<string, object> previousActivatorAttributes = [];

        [Inject]
        private MasaBlazor MasaBlazor { get; set; } = default!;

        [Parameter]
        public bool MenuOffsetX { get; set; }

        [Parameter]
        public StringNumber? MenuNudgeLeft { get; set; }

        [Parameter]
        public StringNumber? MenuNudgeBottom { get; set; }

        public Dictionary<string, object> InternalActivatorAttributes
            => (IsDesktop ? mMenu?.ActivatorAttributes : customMBottomSheet?.ActivatorAttributes) ?? [];

        protected RenderFragment? ComputedActivatorContent
        {
            get
            {
                if (ActivatorContent is null)
                {
                    return null;
                }

                var props = new ActivatorProps(InternalActivatorAttributes);
                return ActivatorContent(props);
            }
        }

        [Parameter]
        public RenderFragment<ActivatorProps> ActivatorContent { get; set; } = default!;

        [Parameter]
        public List<EntryListItem> EntryListItems { get; set; } = [];

        [Parameter]
        public Dictionary<string, object> ActivatorAttributes { get; set; } = [];

        private bool IsDesktop => MasaBlazor.Breakpoint.SmAndUp;

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (previousEntryListItems != EntryListItems)
            {
                internalEntryListItems = [];
                foreach (var item in EntryListItems)
                {
                    var newItem = new EntryListItem(item)
                    {
                        OnClick = EventCallback.Factory.Create(this, () => HandleOnContentClick(item.OnClick))
                    };
                    internalEntryListItems.Add(newItem);
                }

                previousEntryListItems = EntryListItems;
            }

            if (previousActivatorAttributes != ActivatorAttributes)
            {
                //清除旧的Activator的属性，直接Clear是无效的
                foreach (var key in previousActivatorAttributes.Keys)
                {
                    previousActivatorAttributes[key] = false;
                }

                foreach (var item in InternalActivatorAttributes)
                {
                    ActivatorAttributes[item.Key] = item.Value;
                }

                previousActivatorAttributes = ActivatorAttributes;
            }
        }

        private async Task UpdateDisplay(bool value)
        {
            if (!Visible)
            {
                return;
            }

            if (IsDesktop)
            {
                if (customMBottomSheet is not null)
                {
                    await customMBottomSheet.HandleOnOutsideClickAsync();
                }
            }
            else
            {
                if (mMenu is not null)
                {
                    await mMenu.HandleOnOutsideClickAsync();
                }
            }
        }

        private async Task HandleOnContentClick(EventCallback eventCallback)
        {
            await InternalVisibleChanged(false);
            StateHasChanged();
            await eventCallback.InvokeAsync();
        }
    }
}
