using BemIt;
using Masa.Blazor;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public class CustomMButton : MButton
    {
        private static Block _block = new("m-btn");
        private ModifierBuilder _modifierBuilder = _block.CreateModifierBuilder();

        [Parameter]
        public bool Tonal { get; set; }

        protected override void OnParametersSet()
        {
            if (Tonal)
            {
                Text = true;
            }

            base.OnParametersSet();
        }

        protected override IEnumerable<string> BuildComponentClass()
        {
            return base.BuildComponentClass().Concat(
                new[]
                {
                    _modifierBuilder.Add("active",Tonal).Build()
                }
            );
        }
    }
}
