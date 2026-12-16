using Masa.Blazor;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public class CustomMChipGroup : MChipGroup
    {
        private bool _prevIsOverflowing;

        [Parameter]
        public string? ContentClass { get; set; }

        [Parameter]
        public EventCallback<bool> IsOverflowingChanged { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (_prevIsOverflowing != IsOverflowing)
            {
                _prevIsOverflowing = IsOverflowing;
                if (IsOverflowingChanged.HasDelegate)
                {
                    await IsOverflowingChanged.InvokeAsync(IsOverflowing);
                }
            }
        }

        protected override IEnumerable<string> BuildContentClass()
        {
            return base.BuildContentClass().Concat(
                new[] {
                    ContentClass ?? string.Empty
                }
            );
        }
    }
}
