using Masa.Blazor;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public class CustomExpandTransition : ExpandTransition
    {
        [Parameter]
        public bool X { get; set; }

        protected override string SizeProp => X ? "width" : "height";

        protected override void OnParametersSet()
        {
            Name = X ? "expand-x-transition" : "expand-transition";
        }
    }
}
