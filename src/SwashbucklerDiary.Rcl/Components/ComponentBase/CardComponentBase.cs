using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public abstract class CardComponentBase<T> : MyComponentBase
    {
        protected Dictionary<string, object> activatorAttributes = [];

        [Parameter]
        public T Value { get; set; } = default!;

        [Parameter]
        public string? Class { get; set; }

        [Parameter]
        public EventCallback<(T, Dictionary<string, object>)> OnMenu { get; set; }

        [Parameter]
        public EventCallback<T> OnClick { get; set; }

        protected virtual async Task OpenMenu()
        {
            activatorAttributes = [];
            if (OnMenu.HasDelegate)
            {
                await OnMenu.InvokeAsync((Value, activatorAttributes));
            }
        }

        protected virtual async Task HandeOnClick()
        {
            if (OnClick.HasDelegate)
            {
                await OnClick.InvokeAsync(Value);
            }
        }
    }
}
