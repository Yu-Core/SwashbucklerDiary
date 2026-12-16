using BemIt;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public class CustomMDialogDrawer : CustomMDialog
    {
        private static Block _block = new("m-dialog--drawer");
        private ModifierBuilder _modifierBuilder = _block.CreateModifierBuilder();

        [Parameter] public bool Right { get; set; }

        private string ComputedClass => Right ? "m-dialog--drawer-right" : "m-dialog--drawer-left";

        private string ComputedTransition => Right ? "dialog-right-transition" : "dialog-left-transition";

        public override Task SetParametersAsync(ParameterView parameters)
        {
            Width = 256;

            return base.SetParametersAsync(parameters);
        }

        protected override void OnParametersSet()
        {
            Transition = ComputedTransition;

            base.OnParametersSet();
        }

        protected override IEnumerable<string> BuildComponentClass()
        {
            return base.BuildComponentClass().Concat(
                new[]
                {
                    _modifierBuilder
                    .AddClass(ComputedClass)
                    .Build()
                }
            );
        }
    }
}