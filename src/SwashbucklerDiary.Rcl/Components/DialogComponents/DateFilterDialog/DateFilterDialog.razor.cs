using Masa.Blazor;
using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class DateFilterDialog : DialogComponentBase
    {
        private bool _visible;

        private bool showMinDate;

        private bool showMaxDate;

        private string defaultDate = string.Empty;
        private string previousDefaultDate = string.Empty;

        private DateOnly internalMinDate;
        private DateOnly previousInternalMinDate;

        private DateOnly internalMaxDate;
        private DateOnly previousInternalMaxDate;

        [Parameter]
        public override bool Visible
        {
            get => _visible;
            set => SetVisible(value);
        }

        [Parameter]
        public DateOnly MinDate { get; set; }

        [Parameter]
        public EventCallback<DateOnly> MinDateChanged { get; set; }

        [Parameter]
        public DateOnly MaxDate { get; set; }

        [Parameter]
        public EventCallback<DateOnly> MaxDateChanged { get; set; }

        [Parameter]
        public EventCallback OnOK { get; set; }

        [Parameter]
        public EventCallback OnReset { get; set; }

        private static readonly Dictionary<string, DateOnly> DefaultDates = new()
        {
            { "Nearly a month", DateOnly.FromDateTime(DateTime.Now.AddMonths(-1)) },
            { "Nearly three months", DateOnly.FromDateTime(DateTime.Now.AddMonths(-3)) },
            { "Nearly six months", DateOnly.FromDateTime(DateTime.Now.AddMonths(-6)) },
        };

        private StringNumber DefaultDate
        {
            get => defaultDate;
            set => defaultDate = value?.ToString() ?? string.Empty;
        }

        private DateOnly InternalMinDate
        {
            get => internalMinDate;
            set => internalMinDate = value;
        }

        private DateOnly InternalMaxDate
        {
            get => internalMaxDate;
            set => internalMaxDate = value;
        }

        private DateOnly CurrentMinDate => string.IsNullOrWhiteSpace(defaultDate)
            ? InternalMinDate
            : DefaultDates[defaultDate];

        private string MinDateText
            => InternalMinDate == default ? I18n.T("Start time") : InternalMinDate.ToString("d").Replace('/', '-');

        private string MaxDateText
            => InternalMaxDate == default ? I18n.T("End time") : InternalMaxDate.ToString("d").Replace('/', '-');

        private void SetVisible(bool value)
        {
            if (value != Visible)
            {
                _visible = value;
                if (value)
                {
                    defaultDate = previousDefaultDate;
                    InternalMinDate = previousInternalMinDate;
                    InternalMaxDate = previousInternalMaxDate;
                }
            }
        }

        private void SelectDeafultDate()
        {
            InternalMinDate = default;
            InternalMaxDate = default;
        }

        private void OpenMinDateDialog()
        {
            showMinDate = true;
            DefaultDate = string.Empty;
        }

        private void OpenMaxDateDialog()
        {
            showMaxDate = true;
            DefaultDate = string.Empty;
        }

        private async Task HandleOnReset()
        {
            defaultDate = previousDefaultDate = string.Empty;
            InternalMinDate = previousInternalMinDate = default;
            InternalMaxDate = previousInternalMaxDate = default;
            MinDate = default;
            MaxDate = default;
            await MinDateChanged.InvokeAsync(MinDate);
            await MaxDateChanged.InvokeAsync(MaxDate);
            await OnReset.InvokeAsync();
        }

        private async Task HandleOnOK()
        {
            previousDefaultDate = defaultDate;
            previousInternalMinDate = InternalMinDate;
            previousInternalMaxDate = InternalMaxDate;

            await InternalVisibleChanged(false);
            MinDate = CurrentMinDate;
            MaxDate = InternalMaxDate;
            await MinDateChanged.InvokeAsync(MinDate);
            await MaxDateChanged.InvokeAsync(MaxDate);
            await OnOK.InvokeAsync();
        }

    }
}
