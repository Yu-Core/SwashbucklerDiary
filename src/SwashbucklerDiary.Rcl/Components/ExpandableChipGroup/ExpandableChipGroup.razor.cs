using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class ExpandableChipGroup
    {
        private bool column;
        private bool isOverflowing;

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public string? Class { get; set; }

        private void HandleIsOverflowingChanged(bool value)
        {
            if (column)
            {
                return;
            }

            isOverflowing = value;
        }

        private void ExpandOrCollapse()
        {
            column = !column;
        }
    }
}