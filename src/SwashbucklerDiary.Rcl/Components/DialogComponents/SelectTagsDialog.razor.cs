using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class SelectTagsDialog : DialogComponentBase
    {
        private bool showAddTag;

        private bool showSearch;

        private string? _searchText;

        private List<StringNumber> SelectedTagIds = [];

        private List<TagModel> allItems = [];

        private List<TagModel> internalItems = [];

        [Inject]
        public ITagService TagService { get; set; } = default!;

        [Parameter]
        public List<TagModel> Value { get; set; } = [];

        [Parameter]
        public EventCallback<List<TagModel>> ValueChanged { get; set; }

        [Parameter]
        public EventCallback OnSave { get; set; }

        private async Task HandleOnBeforeShowContent()
        {
            allItems = await TagService.QueryAsync();
            UpdateInternalItems();
            SetSelectedTagIds();
        }

        private void HandleOnClose()
        {
            _searchText = string.Empty;
        }

        private async Task HandleOnSave(MouseEventArgs _)
        {
            var tagModels = new List<TagModel>();
            foreach (var item in SelectedTagIds)
            {
                var tagModel = allItems.FirstOrDefault(it => it.Id.ToString() == item.ToString());
                if (tagModel != null)
                {
                    tagModels.Add(tagModel);
                }
            }
            Value = tagModels;

            if (ValueChanged.HasDelegate)
            {
                await ValueChanged.InvokeAsync(tagModels);
            }

            await InternalVisibleChanged(false);
            await OnSave.InvokeAsync();
        }

        private void SetSelectedTagIds()
        {
            List<StringNumber> selectedTagIds = [];
            foreach (var item in Value)
            {
                if (allItems.Any(it => it.Id == item.Id))
                {
                    selectedTagIds.Add(item.Id.ToString());
                }
            }

            SelectedTagIds = selectedTagIds;
        }

        private async Task SaveAddTag(string tagName)
        {
            showAddTag = false;
            if (string.IsNullOrWhiteSpace(tagName))
            {
                return;
            }

            if (allItems.Any(it => it.Name == tagName))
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

            allItems.Insert(0, tag);
            UpdateInternalItems();
            allItems = [.. allItems];

            StateHasChanged();
        }

        private void UpdateInternalItems()
        {
            Expression<Func<TagModel, bool>> exp = BuildExpression();
            internalItems = allItems.Where(exp.Compile()).ToList();
        }

        private Expression<Func<TagModel, bool>> BuildExpression()
        {
            var builder = ExpressionBuilder.Create<TagModel>();
            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                Expression<Func<TagModel, bool>> expSearch
                    = it => !string.IsNullOrEmpty(it.Name) && (it.Name.Contains(_searchText) || SelectedTagIds.Any(t => t.ToString() == it.Id.ToString()));
                builder.And(expSearch);
            }

            return builder.ToExpression();
        }
    }
}
