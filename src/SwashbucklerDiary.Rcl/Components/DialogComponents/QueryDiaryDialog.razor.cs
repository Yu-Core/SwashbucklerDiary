using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using SqlSugar;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class QueryDiaryDialog : DialogComponentBase
    {
        private readonly string scrollContainerId = $"scroll-container-{Guid.NewGuid():N}";

        private string? search;

        private DiaryCardList? diaryList;

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;


        [Parameter]
        public string? Title { get; set; }

        [Parameter]
        public Func<Expression<Func<DiaryModel, bool>>>? CustomQuery { get; set; }

        [Parameter]
        public EventCallback OnAfterShowContent { get; set; }

        [Parameter]
        public RenderFragment? FloatAreaContent { get; set; }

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

            if (CustomQuery is not null)
            {
                var queryExpression = CustomQuery.Invoke();
                expable.And(queryExpression);
            }

            return expable.ToExpression();
        }

        private async Task ClickDiaryCard(DiaryModel diary)
        {
            var route = NavigationManager.GetRoute();
            if (route == $"/read/{diary.Id}")
            {
                await InternalVisibleChanged(false);
                return;
            }

            NavigationManager.NavigateTo($"read/{diary.Id}");
        }
    }
}