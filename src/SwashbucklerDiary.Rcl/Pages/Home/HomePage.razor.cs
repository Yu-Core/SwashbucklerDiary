using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class HomePage : ImportantComponentBase
    {
        private bool showWelcomeText;

        private bool showDate;

        private bool showAddTag;

        private bool showStatisticsCard;

        private string? searchText;

        private StringNumber tab = 0;

        private SwiperTabItems swiperTabItems = default!;

        private DiaryCardList? diaryCardList;

        private TagCardList? tagCardList;

        private DiaryCardList? templateCardList;

        private HomeInsights? homeInsights;

        private readonly List<TabListItem> tabListItems =
        [
            new("border_all","All","all"),
            new("label","Tag","tag"),
            new("space_dashboard","Template","template"),
        ];

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        [Inject]
        private ITagService TagService { get; set; } = default!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                // SwiperActiveItemSelector
                StateHasChanged();
            }
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            showWelcomeText = SettingService.Get(s => s.WelcomeText);
            showDate = SettingService.Get(s => s.IndexDate);
            showStatisticsCard = SettingService.Get(s => s.StatisticsCard);
        }

        protected override async Task OnResume()
        {
            await base.OnResume();

            if (diaryCardList is not null)
            {
                await diaryCardList.RefreshDataAsync();
            }

            if (tagCardList is not null)
            {
                await tagCardList.RefreshDataAsync();
            }

            if (templateCardList is not null)
            {
                await templateCardList.RefreshDataAsync();
            }
        }

        private string? SwiperActiveItemSelector
            => swiperTabItems?.ActiveItem is SwiperTabItem swiperTabItem
            ? $"#{swiperTabItem.Id}"
            : null;

        private void Search()
        {
            string? value = searchText;
            searchText = null;
            string? queryParameters = string.IsNullOrWhiteSpace(value) ? null : $"?query={value}";
            To($"search{queryParameters}");
        }

        private async ValueTask<ItemsProviderResult<DiaryModel>> LoadDiariesAsync(ItemsProviderRequest request, List<SortOption<DiaryModel>> sortOptions)
        {
            var parameters = new VirtualizeQueryParameters
            {
                StartIndex = request.StartIndex,
                Count = request.Count
            };
            var diaries = await DiaryService.QueryDiaryVirtualizeListAsync(parameters, sortOptions);
            return new ItemsProviderResult<DiaryModel>(diaries, parameters.TotalItemCount);
        }

        private async ValueTask<ItemsProviderResult<TagModel>> LoadTagsAsync(ItemsProviderRequest request, List<SortOption<TagModel>> sortOptions)
        {
            var parameters = new VirtualizeQueryParameters
            {
                StartIndex = request.StartIndex,
                Count = request.Count
            };
            var tags = await TagService.QueryVirtualizeListAsync(parameters, sortOptions);
            return new ItemsProviderResult<TagModel>(tags, parameters.TotalItemCount);
        }

        private async ValueTask<ItemsProviderResult<DiaryModel>> LoadTemplatesAsync(ItemsProviderRequest request, List<SortOption<DiaryModel>> sortOptions)
        {
            var parameters = new VirtualizeQueryParameters
            {
                StartIndex = request.StartIndex,
                Count = request.Count
            };
            var diaries = await DiaryService.QueryTemplateVirtualizeListAsync(parameters, sortOptions);
            return new ItemsProviderResult<DiaryModel>(diaries, parameters.TotalItemCount);
        }

        private async Task HandleDiaryCardListDataChanged()
        {
            if (tagCardList is not null)
            {
                await tagCardList.RefreshDataAsync();
            }

            if (homeInsights is not null)
            {
                await homeInsights.UpdateOptionsAsync();
            }
        }
    }
}
