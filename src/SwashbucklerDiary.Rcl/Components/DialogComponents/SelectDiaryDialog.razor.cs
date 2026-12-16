using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using SqlSugar;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class SelectDiaryDialog : DialogComponentBase
    {
        private readonly string scrollContainerId = $"scroll-container-{Guid.NewGuid():N}";

        private string? search;

        private DiaryCardList? diaryList;

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        [Parameter]
        public DiaryModel? ExcludeItem { get; set; }

        [Parameter]
        public EventCallback<DiaryModel> OnOK { get; set; }

        [Parameter]
        public EventCallback OnAfterShowContent { get; set; }

        private async void HandleOnBeforeShowContent()
        {
            diaryList?.UpdateSettings();
            await RefreshDiaryListAsync();

            await InvokeAsync(StateHasChanged);
        }

        private void HandleOnClose()
        {
            search = string.Empty;
        }

        private async Task RefreshDiaryListAsync()
        {
            if (diaryList is not null)
            {
                await diaryList.RefreshDataAsync();
            }
        }

        private async ValueTask<ItemsProviderResult<DiaryModel>> LoadDiariesAsync(ItemsProviderRequest request, List<SortOption<DiaryModel>> sortOptions)
        {
            var parameters = new VirtualizeQueryParameters
            {
                StartIndex = request.StartIndex,
                Count = request.Count
            };
            var diaries = await DiaryService.QueryDiaryVirtualizeListAsync(parameters, sortOptions, BuildExpression());
            return new ItemsProviderResult<DiaryModel>(diaries, parameters.TotalItemCount);
        }

        private Expression<Func<DiaryModel, bool>> BuildExpression()
        {
            var expable = Expressionable.Create<DiaryModel>();
            if (!string.IsNullOrWhiteSpace(search))
            {
                Expression<Func<DiaryModel, bool>> expSearch
                    = it => (it.Title ?? string.Empty).Contains(search ?? string.Empty, StringComparison.CurrentCultureIgnoreCase)
                    || (it.Content ?? string.Empty).Contains(search ?? string.Empty, StringComparison.CurrentCultureIgnoreCase);
                expable.And(expSearch);
            }

            if (ExcludeItem is not null)
            {
                expable.And(it => it.Id != ExcludeItem.Id);
            }

            return expable.ToExpression();
        }
    }
}