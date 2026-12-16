using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class MultiSizeDrawer : DialogComponentBase
    {
        [Parameter]
        public string? Title { get; set; }

        [Parameter]
        public bool Eager { get; set; }

        [Parameter]
        public string? MobileTransition { get; set; }

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public EventCallback OnAfterShowContent { get; set; }

        [Parameter]
        public EventCallback OnBeforeShowContent { get; set; }

        [Parameter]
        public EventCallback OnClose { get; set; }
    }
}