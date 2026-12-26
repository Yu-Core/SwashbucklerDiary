using Masa.Blazor.Presets.MobilePicker;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SwashbucklerDiary.Rcl.Components
{
    // The accessor signatures must match the generic definitions in the installed MASA.Blazor version.
    internal static class MobilePickerBaseAccessors<TColumn, TColumnItem, TColumnItemValue, TValue>
    {
        [DynamicDependency("_internalValueChanged", typeof(MobilePickerBase<,,,>))]
        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_internalValueChanged")]
        internal static extern ref Func<bool, Task>? GetInternalValueChanged(MobilePickerBase<TColumn, TColumnItem, TColumnItemValue, TValue> picker);

        [DynamicDependency("InternalValue", typeof(MobilePickerBase<,,,>))]
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_InternalValue")]
        internal static extern List<TColumnItemValue> GetInternalValue(MobilePickerBase<TColumn, TColumnItem, TColumnItemValue, TValue> picker);

        [DynamicDependency("OnCancel", typeof(MobilePickerBase<,,,>))]
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnCancel")]
        internal static extern Task OnCancel(MobilePickerBase<TColumn, TColumnItem, TColumnItemValue, TValue> picker);

        [DynamicDependency("HandleOnConfirm", typeof(MobilePickerBase<,,,>))]
        [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "HandleOnConfirm")]
        internal static extern Task HandleOnConfirm(MobilePickerBase<TColumn, TColumnItem, TColumnItemValue, TValue> picker);
    }
}
