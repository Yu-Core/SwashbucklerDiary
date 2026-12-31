using Masa.Blazor.Presets;
using PMobileDatePickerAccessors = SwashbucklerDiary.Rcl.Components.MobilePickerBaseAccessors<Masa.Blazor.Presets.DateColumn, Masa.Blazor.Presets.DateColumn, int, System.DateOnly>;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class CustomPMobileDatePicker : PMobileDatePicker
    {
        private Func<bool, Task>? InternalValueChanged =>
            PMobileDatePickerAccessors.GetInternalValueChanged(this);

        private List<int> InternalValue =>
            PMobileDatePickerAccessors.GetInternalValue(this);

        private Task OnCancel() => PMobileDatePickerAccessors.OnCancel(this);

        private Task HandleOnConfirm() => PMobileDatePickerAccessors.HandleOnConfirm(this);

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