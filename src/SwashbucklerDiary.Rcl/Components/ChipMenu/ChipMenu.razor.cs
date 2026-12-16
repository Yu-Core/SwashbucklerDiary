using Masa.Blazor;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class ChipMenu<TItem, TItemValue> : DialogComponentBase
    {
        private StringNumber? internalValue;
        private List<TItem> internalItems = [];

        [Parameter]
        public TItemValue Value
        {
            get => GetValue(default(TItemValue));
            set => SetValue(value);
        }

        [Parameter]
        public EventCallback<TItemValue> ValueChanged { get; set; }

        [Parameter]
        public EventCallback<TItemValue> OnChange { get; set; }

        [Parameter, EditorRequired]
        public IEnumerable<TItem> Items
        {
            get => GetValue((IEnumerable<TItem>)new List<TItem>())!;
            set => SetValue(value, disableIListAlwaysNotifying: true);
        }

        [Parameter]
        public Func<TItem, string>? ItemText { get; set; }

        [Parameter]
        public Func<TItem, TItemValue>? ItemValue { get; set; }

        [Parameter]
        public bool Mandatory { get; set; } = true;

        [Parameter]
        public bool Disabled { get; set; }

        [Parameter]
        public string? Class { get; set; }

        [Parameter]
        public string? Placeholder { get; set; }

        private string ActivatorText => TryGetSelectedItem(out var item) ? InternalItemText(item) : InternalPlaceholder;

        private string InternalPlaceholder => Placeholder is null ? string.Empty : I18n.T(Placeholder);

        protected override void RegisterWatchers(PropertyWatcher watcher)
        {
            base.RegisterWatchers(watcher);

            watcher.Watch<IEnumerable<TItem>>(nameof(Items), OnItemsChange, immediate: true)
                .Watch<TItemValue>(nameof(Value), OnValueChange, immediate: true);
        }

        private void OnItemsChange()
        {
            internalItems = Items?.ToList() ?? [];
            SyncInternalValue();
            StateHasChanged();
        }

        private void OnValueChange()
        {
            SyncInternalValue();
            StateHasChanged();
        }

        private void SyncInternalValue()
        {
            if (internalItems.Count == 0)
            {
                internalValue = null;
                return;
            }

            var selectedItemIndex = internalItems.FindIndex(item => EqualityComparer<TItemValue>.Default.Equals(InternalItemValue(item), Value));
            if (selectedItemIndex >= 0)
            {
                internalValue = selectedItemIndex;
                return;
            }

            if (!Mandatory)
            {
                internalValue = null;
                return;
            }

            internalValue = 0;
            Value = InternalItemValue(internalItems[0]);
        }

        private async Task InternalValueChanged(StringNumber? value)
        {
            if (internalItems.Count == 0)
            {
                await InternalVisibleChanged(false);
                return;
            }

            var selectedItemIndex = value?.ToInt32() ?? -1;
            if (selectedItemIndex < 0 || selectedItemIndex >= internalItems.Count)
            {
                await InternalVisibleChanged(false);
                return;
            }

            var selectedValue = InternalItemValue(internalItems[selectedItemIndex]);
            var changed = !EqualityComparer<TItemValue>.Default.Equals(Value, selectedValue);
            internalValue = value;
            Value = selectedValue;

            if (changed && ValueChanged.HasDelegate)
            {
                await ValueChanged.InvokeAsync(Value);
            }

            if (changed && OnChange.HasDelegate)
            {
                await OnChange.InvokeAsync(Value);
            }

            await InternalVisibleChanged(false);
        }

        private bool TryGetSelectedItem(out TItem item)
        {
            var selectedItem = internalItems.FirstOrDefault(it => EqualityComparer<TItemValue>.Default.Equals(InternalItemValue(it), Value));
            if (selectedItem is null)
            {
                item = default!;
                return false;
            }

            item = selectedItem;
            return true;
        }

        private string InternalItemText(TItem item)
        {
            if (ItemText is not null)
            {
                return ItemText.Invoke(item);
            }

            if (item is KeyValuePair<string, TItemValue> k)
            {
                return I18n.T(k.Key);
            }

            if (item is string s)
            {
                return I18n.T(s);
            }

            return item?.ToString() ?? string.Empty;
        }

        private TItemValue InternalItemValue(TItem item)
        {
            if (ItemValue is not null)
            {
                return ItemValue.Invoke(item);
            }

            if (item is KeyValuePair<string, TItemValue> k)
            {
                return k.Value;
            }

            if (item is TItemValue itemValue)
            {
                return itemValue;
            }

            return default!;
        }
    }
}
