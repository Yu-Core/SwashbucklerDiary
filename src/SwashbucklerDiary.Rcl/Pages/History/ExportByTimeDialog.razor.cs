using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class ExportByTimeDialog : DialogComponentBase
    {
        private bool showExport;

        private List<EntryListItem> items = [];

        private List<DiaryModel> exportDiaries = [];

        [Inject]
        protected IDiaryService DiaryService { get; set; } = default!;

        [Parameter]
        public DateOnly Value { get; set; }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            items =
            [
                new(this,"mdi:mdi-alpha-d", "Export this day diaries", ExportThisDay),
                new(this,"mdi:mdi-alpha-m", "Export this month diaries", ExportThisMonth),
                new(this,"mdi:mdi-alpha-y", "Export this year diaries", ExportThisYear),
            ];
        }

        private Task ExportThisDay()
            => ExportThisTime("yyyy-MM-dd");

        private Task ExportThisMonth()
            => ExportThisTime("yyyy-MM");

        private Task ExportThisYear()
            => ExportThisTime("yyyy");

        private async Task ExportThisTime(string format)
        {
            await InternalVisibleChanged(false);
            await InvokeAsync(StateHasChanged);

            var dateTimeString = Value.ToDateTime(TimeOnly.MinValue).ToString(format);
            Expression<Func<DiaryModel, bool>> expression =
                it => it.CreateTime.ToString(format) == dateTimeString;
            exportDiaries = await DiaryService.QueryDiariesAsync(expression);
            if (exportDiaries.Count == 0)
            {
                await AlertService.InfoAsync(I18n.T("No diary"));
                return;
            }

            showExport = true;
        }
    }
}
