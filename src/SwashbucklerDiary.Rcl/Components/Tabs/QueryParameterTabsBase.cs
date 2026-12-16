using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Components
{
    public class QueryParameterTabsBase : ComponentBase
    {
        const string defaultQueryParameterKey = "tabs";

        private StringNumber? previousValue;

        [Inject]
        private NavigationManager NavigationManager { get; set; } = default!;

        [Parameter]
        public StringNumber? Value { get; set; }

        [Parameter]
        public EventCallback<StringNumber?> ValueChanged { get; set; }

        [Parameter]
        public string? QueryParameterKey { get; set; }

        [Parameter]
        public List<TabListItem> Items { get; set; } = [];

        private string InternalQueryParameterKey
            => string.IsNullOrEmpty(QueryParameterKey) ? defaultQueryParameterKey : QueryParameterKey;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            await InitValueAsync();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (previousValue != Value)
            {
                previousValue = Value;
                UpdateQueryParameter();
            }
        }

        private async Task InitValueAsync()
        {
            var uri = new Uri(NavigationManager.Uri);
            var queryString = QueryHelpers.ParseQuery(uri.Query);
            if (queryString.TryGetValue(InternalQueryParameterKey, out var queryParameterValue))
            {
                var index = Items.FindIndex(it => it.Value == queryParameterValue.ToString());
                if (index >= 0)
                {
                    Value = previousValue = index;
                    if (ValueChanged.HasDelegate)
                    {
                        await ValueChanged.InvokeAsync(Value);
                    }

                    return;
                }
            }

            if (Value is not null)
            {
                UpdateQueryParameter();
                return;
            }

            Value = previousValue = 0;
        }

        private void UpdateQueryParameter()
        {
            var index = Value?.ToInt32() ?? 0;
            var uri = NavigationManager.GetUriWithQueryParameter(InternalQueryParameterKey, Items[index].Value);
            NavigationManager.NavigateTo(uri, replace: true);
        }
    }
}
