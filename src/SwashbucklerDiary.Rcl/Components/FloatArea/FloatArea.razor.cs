using BemIt;
using Masa.Blazor.Core;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class FloatArea : MasaComponentBase
    {
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public bool Absolute { get; set; }

        [Parameter]
        public bool Fixed { get; set; }

        [Parameter]
        public bool Sticky { get; set; }

        [Parameter]
        public bool Top { get; set; }

        [Parameter]
        public bool Bottom { get; set; }

        [Parameter]
        public bool Left { get; set; }

        [Parameter]
        public bool Right { get; set; }

        [Parameter]
        public bool Center { get; set; }

        [Parameter]
        public bool Row { get; set; }

        private static Block _block = new("float-area");
        private ModifierBuilder _blockModifierBuilder = _block.CreateModifierBuilder();

        protected override IEnumerable<string> BuildComponentClass()
        {
            yield return _blockModifierBuilder
                .Add(Absolute)
                .Add(Bottom)
                .Add(Fixed)
                .Add(Sticky)
                .Add(Left)
                .Add(Right)
                .Add(Top)
                .Add(Center)
                .Add(Row)
                .Add("column", !Row)
                .Build();
        }
    }
}