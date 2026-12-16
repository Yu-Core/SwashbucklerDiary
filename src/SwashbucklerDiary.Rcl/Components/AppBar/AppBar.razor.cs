using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class AppBar
    {
        [Parameter]
        public string? Title { get; set; }

        [Parameter]
        public string? Class { get; set; }

        [Parameter]
        public string? Style { get; set; }

        [Parameter]
        public bool Mobile { get; set; }

        [Parameter]
        public bool Desktop { get; set; }

        [Parameter]
        public bool DesktopOnlyTitle { get; set; }

        [Parameter]
        public EventCallback<MouseEventArgs> OnClick { get; set; }

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        private bool InternalMobile => Mobile || !Desktop;

        private bool InternalDesktop => Desktop || !Mobile;
    }
}
