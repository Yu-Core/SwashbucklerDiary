using Masa.Blazor;
using Masa.Blazor.Extensions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Globalization;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class HistoryPage : ImportantComponentBase
    {
        private bool normalCalendarVisible = true;

        private bool showFloatCalendar;

        private bool showExportThisTime;

        private bool showMenu;

        private bool showConfirmMerge;

        private int firstDayOfWeek;

        private readonly string scrollContainerId = $"scroll-container-{Guid.NewGuid():N}";

        private string scrollContainerSelector = string.Empty;

        private DateOnly[] eventsDates = [];

        private Guid datePickerKey = Guid.NewGuid();

        private List<EntryListItem> menuItems = [];

        private DiaryCardList? diaryCardList;

        [Inject]
        private IDiaryFileManager DiaryFileManager { get; set; } = default!;

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            await UpdateEventsDates();
        }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            scrollContainerSelector = $"#{scrollContainerId}";
            menuItems =
            [
                new(this, "mdi:mdi-export", "Export diaries", ()=>showExportThisTime = true),
                new(this, "merge", "Merge diaries", ()=>showConfirmMerge = true),
            ];
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            firstDayOfWeek = SettingService.Get(it => it.FirstDayOfWeek);
        }

        protected override void RegisterWatchers(PropertyWatcher watcher)
        {
            base.RegisterWatchers(watcher);

            watcher.Watch<DateOnly>(nameof(SelectedDate), () =>
            {
                Task.Run(async () =>
                {
                    await Task.Delay(200);
                    await JS.ScrollTo(scrollContainerSelector, 0);
                });
            }, immediate: false);
        }

        protected override async Task OnResume()
        {
            await base.OnResume();

            await RefreshDiaryCardListAsync();
            await UpdateEventsDates();
        }

        private DateOnly SelectedDate
        {
            get => GetValue(DateOnly.FromDateTime(DateTime.Now));
            set => SetValue(value);
        }

        private async Task UpdateEventsDates()
        {
            eventsDates = await DiaryService.QueryDistinctDatesAsync();
        }

        private void HandleIntersectChanged(bool value)
        {
            if (IsThisPage)
            {
                normalCalendarVisible = value;
            }
        }

        private void ResetCalendar()
        {
            datePickerKey = Guid.NewGuid();
            SelectedDate = DateOnly.FromDateTime(DateTime.Now);
        }

        private async Task ConfirmMerge()
        {
            showConfirmMerge = false;
            StateHasChanged();

            var expression = BuildQueryExpression();
            var diaries = await DiaryService.QueryDiariesAsync(expression);
            if (diaries.Count < 2)
            {
                return;
            }

            AlertService.StartLoading();

            try
            {
                await DiaryFileManager.MergedDiariesAsync(diaries);
                await RefreshDiaryCardListAsync();
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private async ValueTask<ItemsProviderResult<DiaryModel>> LoadDiariesAsync(ItemsProviderRequest request, List<SortOption<DiaryModel>> sortOptions)
        {
            var parameters = new VirtualizeQueryParameters
            {
                StartIndex = request.StartIndex,
                Count = request.Count
            };
            var expression = BuildQueryExpression();
            var diaries = await DiaryService.QueryVirtualizeListAsync(parameters, sortOptions, expression);
            return new ItemsProviderResult<DiaryModel>(diaries, parameters.TotalItemCount);
        }

        private Expression<Func<DiaryModel, bool>> BuildQueryExpression()
        {
            var selectedDateString = SelectedDate.ToString("yyyy-MM-dd");
            return it => it.CreateTime.ToString("yyyy-MM-dd") == selectedDateString;
        }

        private void ToWrite()
            => To($"write?CreateDate={SelectedDate.ToString(CultureInfo.InvariantCulture)}");

        private async Task RefreshDiaryCardListAsync()
        {
            if (diaryCardList is not null)
            {
                await diaryCardList.RefreshDataAsync();
            }
        }
    }
}
