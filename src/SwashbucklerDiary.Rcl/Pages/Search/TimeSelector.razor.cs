using Microsoft.AspNetCore.Components;

namespace SwashbucklerDiary.Rcl.Pages.Search
{
    public partial class TimeSelector
    {
        private bool showMinDate;
        private bool showMaxDate;

        [Parameter]
        public DateOnly MinDate { get; set; }

        [Parameter]
        public EventCallback<DateOnly> MinDateChanged { get; set; }

        [Parameter]
        public DateOnly MaxDate { get; set; }

        [Parameter]
        public EventCallback<DateOnly> MaxDateChanged { get; set; }

        [Parameter]
        public EventCallback OnUpdate { get; set; }

        private string MinDateText
            => MinDate == default ? I18n.T("Start time") : MinDate.ToString("d").Replace('/', '-');

        private string MaxDateText
            => MaxDate == default ? I18n.T("End time") : MaxDate.ToString("d").Replace('/', '-');

        private DateOnly? InternalMinDate
            => MinDate == default ? null : MinDate;

        private DateOnly? InternalMaxDate
            => MaxDate == default ? null : MaxDate;

        private async Task InternalMinDateChanged(DateOnly value)
        {
            MinDate = value;
            if (MinDateChanged.HasDelegate)
            {
                await MinDateChanged.InvokeAsync(MinDate);
            }

            if (OnUpdate.HasDelegate)
            {
                await OnUpdate.InvokeAsync();
            }
        }

        private async Task InternalMaxDateChanged(DateOnly value)
        {
            MaxDate = value;
            if (MaxDateChanged.HasDelegate)
            {
                await MaxDateChanged.InvokeAsync(MaxDate);
            }

            if (OnUpdate.HasDelegate)
            {
                await OnUpdate.InvokeAsync();
            }
        }
    }
}