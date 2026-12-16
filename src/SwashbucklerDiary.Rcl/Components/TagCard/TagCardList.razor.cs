using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class TagCardList : CardListComponentBase<TagModel>
    {
        private bool showDelete;

        private bool showRename;

        private bool showExport;

        private bool showUsedSituation;

        private List<DiaryModel> exportDiaries = [];

        [Inject]
        private ITagService TagService { get; set; } = default!;

        [Parameter]
        public bool ShowAdd { get; set; }

        [Parameter]
        public EventCallback<bool> ShowAddChanged { get; set; }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            sortOptions = new Dictionary<string, SortOption<TagModel>>
            {
                ["Count - Reverse order"] = new(it => it.Diaries.Count(), true),
                ["Count - Positive order"] = new(it => it.Diaries.Count(), false),
                ["Name - Reverse order"] = new(it => it.Name, true),
                ["Name - Positive order"] = new(it => it.Name, false),
                ["Create Time - Reverse order"] = new(it => it.CreateTime, true),
                ["Create Time - Positive order"] = new(it => it.CreateTime, false),
                ["Update Time - Reverse order"] = new(it => it.UpdateTime, true),
                ["Update Time - Positive order"] = new(it => it.UpdateTime, false),
            };

            menuItems =
            [
                new(this, "edit_square", "Rename", Rename),
                new(this, "mdi:mdi-delete-outline", "Delete", Delete),
                new(this, "mdi:mdi-export", "Export", Export),
                new(this, "sort", "Sort", OpenSortDialog),
            ];
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            var tagSort = SettingService.Get(s => s.TagSort);
            if (!string.IsNullOrEmpty(tagSort) && SortKeys.Contains(tagSort))
            {
                sortKey = tagSort;
            }
            else
            {
                sortKey = SortKeys.First();
            }
        }

        private async Task ConfirmDelete()
        {
            showDelete = false;
            bool flag = await TagService.DeleteAsync(SelectedItem);
            if (flag)
            {
                await InternalRefreshDataAsync();
                await AlertService.SuccessAsync(I18n.T("Delete successfully"));
            }
            else
            {
                await AlertService.ErrorAsync(I18n.T("Delete failed"));
            }
        }

        private async Task SaveAdd(string tagName)
        {
            await InternalShowAddChanged(false);

            if (string.IsNullOrWhiteSpace(tagName))
            {
                return;
            }

            bool exist = await TagService.AnyAsync(it => it.Name == tagName);
            if (exist)
            {
                await AlertService.WarningAsync(I18n.T("Tag already exists"), I18n.T("Do not add again"));
                return;
            }

            TagModel tag = new()
            {
                Name = tagName
            };
            var flag = await TagService.AddAsync(tag);
            if (!flag)
            {
                await AlertService.ErrorAsync(I18n.T("Add failed"));
                return;
            }

            await InternalRefreshDataAsync();
        }

        private async Task ConfirmRename(string tagName)
        {
            showRename = false;
            if (string.IsNullOrWhiteSpace(tagName))
            {
                return;
            }

            bool exist = await TagService.AnyAsync(it => it.Name == tagName && it.Id != SelectedItem.Id);
            if (exist)
            {
                await AlertService.WarningAsync(I18n.T("Tag already exists"), I18n.T("Do not add again"));
                return;
            }

            SelectedItem.Name = tagName;
            SelectedItem.UpdateTime = DateTime.Now;
            bool flag = await TagService.UpdateAsync(SelectedItem, it => new { it.Name, it.UpdateTime });
            if (!flag)
            {
                await AlertService.ErrorAsync(I18n.T("Change failed"));
            }

            await InternalRefreshDataAsync();
        }

        private void Rename()
        {
            showRename = true;
        }

        private void Delete()
        {
            showDelete = true;
        }

        private async Task Export()
        {
            var newTag = await TagService.FindIncludesAsync(SelectedItem.Id);
            var diaries = newTag.Diaries;
            if (diaries is null || diaries.Count == 0)
            {
                await AlertService.InfoAsync(I18n.T("No diary"));
                return;
            }

            exportDiaries = diaries;
            showExport = true;
        }

        private async Task SortChanged(string value)
        {
            await SettingService.SetAsync(s => s.TagSort, value);
            await InternalRefreshDataAsync();
        }

        private async Task InternalShowAddChanged(bool value)
        {
            ShowAdd = value;
            if (ShowAddChanged.HasDelegate)
            {
                await ShowAddChanged.InvokeAsync(value);
            }
        }

        private void ClickCard(TagModel tag)
        {
            SelectedItem = tag;
            showUsedSituation = true;
        }

        private Expression<Func<DiaryModel, bool>> BuildUsedSituationExpression()
        {
            Expression<Func<DiaryModel, bool>> expression
                = it => it.Tags.Any(t => t.Id == SelectedItem.Id);
            return expression;
        }

        private void ToWrite()
        {
            NavigationManager.NavigateTo($"write?tagId={SelectedItem.Id}");
        }
    }
}
