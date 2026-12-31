using Masa.Blazor.Presets;
using PMobileTimePickerAccessors = SwashbucklerDiary.Rcl.Components.MobilePickerBaseAccessors<Masa.Blazor.Presets.TimeColumn, Masa.Blazor.Presets.TimeColumn, int, System.TimeOnly>;


namespace SwashbucklerDiary.Rcl.Components
{
    public partial class CustomPMobileTimePicker : PMobileTimePicker
    {
        private Func<bool, Task>? InternalValueChanged =>
            PMobileTimePickerAccessors.GetInternalValueChanged(this);

        private List<int> InternalValue =>
            PMobileTimePickerAccessors.GetInternalValue(this);

        private Task OnCancel() => PMobileTimePickerAccessors.OnCancel(this);

        private Task HandleOnConfirm() => PMobileTimePickerAccessors.HandleOnConfirm(this);

        protected override void HandleValueChanged(List<int> val)
        {
            var internalValue = InternalValue;
            for (var i = val.Count; i < internalValue.Count; i++)
            {
                val.Add(internalValue[i]);
            }

            base.HandleValueChanged(val);
        }
    }
}