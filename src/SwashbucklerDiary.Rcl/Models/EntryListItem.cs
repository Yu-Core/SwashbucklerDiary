using Microsoft.AspNetCore.Components;
using OneOf;

namespace SwashbucklerDiary.Rcl.Models
{
    public class EntryListItem
    {
        protected TFunc<string> _title = default!;

        protected TFunc<string> _subtitle = default!;

        protected TFunc<string> _icon = default!;

        protected Func<bool>? _funcShow;

        public string? Title => _title.ToT();

        public string? Subtitle => _subtitle.ToT();

        public string? Icon => _icon.ToT();

        public bool Show => _funcShow?.Invoke() ?? true;

        public EventCallback OnClick { get; set; }

        public EntryListItem(EntryListItem entryListItem)
        {
            _icon = entryListItem._icon;
            _title = entryListItem._title;
            _subtitle = entryListItem._subtitle;
            _funcShow = entryListItem._funcShow;
            OnClick = entryListItem.OnClick;
        }

        protected EntryListItem(Func<bool>? funcShow)
        {
            _funcShow = funcShow;
        }

        protected EntryListItem(object receiver, Action actionOnClick, Func<bool>? funcShow) : this(funcShow)
        {
            OnClick = EventCallback.Factory.Create(receiver, actionOnClick);
        }

        protected EntryListItem(object receiver, Func<Task> funcOnClick, Func<bool>? funcShow) : this(funcShow)
        {
            OnClick = EventCallback.Factory.Create(receiver, funcOnClick);
        }

        public EntryListItem(object receiver, string title, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, actionOnClick, funcShow)
        {
            _title = title;
        }

        public EntryListItem(object receiver, Func<string> funcTitle, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, actionOnClick, funcShow)
        {
            _title = funcTitle;
        }

        public EntryListItem(object receiver, string title, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, funcOnClick, funcShow)
        {
            _title = title;
        }

        public EntryListItem(object receiver, Func<string> funcTitle, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, funcOnClick, funcShow)
        {
            _title = funcTitle;
        }

        public EntryListItem(object receiver, string icon, string title, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, title, actionOnClick, funcShow)
        {
            _icon = icon;
        }

        public EntryListItem(object receiver, string icon, string title, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, title, funcOnClick, funcShow)
        {
            _icon = icon;
        }

        public EntryListItem(object receiver, Func<string> funcIcon, string title, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, title, actionOnClick, funcShow)
        {
            _icon = funcIcon;
        }

        public EntryListItem(object receiver, Func<string> funcIcon, string title, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, title, funcOnClick, funcShow)
        {
            _icon = funcIcon;
        }

        public EntryListItem(object receiver, string icon, Func<string> funcTitle, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, funcTitle, actionOnClick, funcShow)
        {
            _icon = icon;
        }

        public EntryListItem(object receiver, string icon, Func<string> funcTitle, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, funcTitle, funcOnClick, funcShow)
        {
            _icon = icon;
        }

        public EntryListItem(object receiver, Func<string> funcIcon, Func<string> funcTitle, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, funcTitle, actionOnClick, funcShow)
        {
            _icon = funcIcon;
        }

        public EntryListItem(object receiver, Func<string> funcIcon, Func<string> funcTitle, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, funcTitle, funcOnClick, funcShow)
        {
            _icon = funcIcon;
        }

        public EntryListItem(object receiver, string icon, string title, string subtitle, Action actionOnClick, Func<bool>? funcShow = null) : this(receiver, icon, title, actionOnClick, funcShow)
        {
            _subtitle = subtitle;
        }

        public EntryListItem(object receiver, string icon, string title, string subtitle, Func<Task> funcOnClick, Func<bool>? funcShow = null) : this(receiver, icon, title, funcOnClick, funcShow)
        {
            _subtitle = subtitle;
        }
    }

    public class EntryListItem<T> : EntryListItem
    {
        public T Value { get; set; }

        public EntryListItem(object receiver, string icon, string title, Action<T> actionOnClick, T value, Func<bool>? funcShow = null) : base(funcShow)
        {
            _icon = icon;
            _title = title;
            Value = value;
            OnClick = EventCallback.Factory.Create(receiver, () => actionOnClick.Invoke(Value));
        }

        public EntryListItem(object receiver, string icon, string title, Func<T, Task> funcOnClick, T value, Func<bool>? funcShow = null) : base(funcShow)
        {
            _icon = icon;
            _title = title;
            Value = value;
            OnClick = EventCallback.Factory.Create(receiver, () => funcOnClick.Invoke(Value));
        }
    }

    [GenerateOneOf]
    public partial class TFunc<T> : OneOfBase<T, Func<T>>
    {
        public T ToT() => Match(
            t0 => t0,
            t1 => t1.Invoke()
        );

        public static bool operator ==(TFunc<T>? left, TFunc<T>? right)
        {
            if (Equals(left, right))
            {
                return true;
            }

            if (left is null || right is null)
            {
                return false;
            }

            return left.Value == right.Value;
        }

        public static bool operator !=(TFunc<T>? left, TFunc<T>? right)
        {
            if (Equals(left, right))
            {
                return false;
            }

            if (left is null || right is null)
            {
                return true;
            }

            return left.Value != right.Value;
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

    }
}
