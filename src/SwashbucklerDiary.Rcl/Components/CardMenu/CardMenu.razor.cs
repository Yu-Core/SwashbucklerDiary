using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class CardMenu
    {
        private List<EntryListItem> previousEntryListItems = [];
        private List<EntryListItem> internalEntryListItems = [];

        [Parameter]
        public bool Top { get; set; }

        [Parameter]
        public bool Bottom { get; set; }

        [Parameter]
        public bool Left { get; set; }

        [Parameter]
        public bool Right { get; set; }

        [Parameter]
        public bool Auto { get; set; }

        [Parameter]
        public int NudgeTop { get; set; }

        [Parameter]
        public int NudgeBottom { get; set; }

        [Parameter]
        public int NudgeLeft { get; set; }

        [Parameter]
        public int NudgeRight { get; set; }

        [Parameter]
        public bool OffsetX { get; set; }

        [Parameter]
        public bool OffsetY { get; set; }

        [Parameter]
        public RenderFragment<ActivatorProps> ActivatorContent { get; set; } = default!;

        [Parameter]
        public List<EntryListItem> EntryListItems { get; set; } = [];

        private int InternalNudgeTop => Top ? NudgeTop : 0;
        private int InternalNudgeBottom => Bottom ? NudgeBottom : 0;
        private int InternalNudgeLeft => Left ? NudgeLeft : 0;
        private int InternalNudgeRight => Right ? NudgeRight : 0;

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
        }

        private async Task HandleOnContentClick(EventCallback eventCallback)
        {
            await InternalVisibleChanged(false);
            StateHasChanged();
            await eventCallback.InvokeAsync();
        }
    }
}