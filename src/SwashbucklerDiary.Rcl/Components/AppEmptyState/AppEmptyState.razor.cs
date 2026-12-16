using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class AppEmptyState
    {
        [Parameter]
        public string? Title { get; set; }

        [Parameter]
        public string? Text { get; set; }

        [Parameter]
        public RenderFragment? ActionsContent { get; set; }
    }
}