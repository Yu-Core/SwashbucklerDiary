using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class DiaryCardList : CardListComponentBase<DiaryModel>
    {
        private bool showDelete;

        private bool showSelectTag;

        private bool showExport;

        private bool showSetPrivacy;

        private bool showIcon;

        private bool showTags;

        private bool showLocation;

        private bool privacyMode;

        private string? urlScheme;

        private List<DiaryModel> exportDiaries = [];

        private readonly DiaryCardListOptions options = new();

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        [Parameter]
        public bool Template
        {
            get => options.Template;
            set => options.Template = value;
        }

        [Parameter]
        public EventCallback<DiaryModel> OnClick { get; set; }

        [Parameter]
        public RenderFragment? EmptyContent { get; set; }

        [Parameter]
        public RenderFragment? EmptyActionsContent { get; set; }

        protected override bool ShowMenu
        {
            get => options.ShowMenu;
            set => options.ShowMenu = value;
        }

        protected override DiaryModel SelectedItem
        {
            get => options.SelectedItemValue;
            set => options.SelectedItemValue = value;
        }

        private List<TagModel> SelectedTags
        {
            get => SelectedItem.Tags ?? [];
            set => SelectedItem.Tags = value;
        }

        public void UpdateSettings()
            => ReadSettings();

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            sortOptions = new Dictionary<string, SortOption<DiaryModel>>
            {
                ["Time - Reverse order"] = new(it => it.CreateTime, true),
                ["Time - Positive order"] = new(it => it.CreateTime, false),
                ["Update Time - Reverse order"] = new(it => it.UpdateTime, true),
                ["Update Time - Positive order"] = new(it => it.UpdateTime, false),
            };

            menuItems =
            [
                new(this, "label", "Tag", OpenTagDialog),
                new(this, "content_copy", "Copy", Copy),
                new(this, "mdi:mdi-delete-outline", "Delete", Delete),
                new(this, "vertical_align_top", TopText, Topping),
                new(this, "mdi:mdi-export", "Export", Export),
                new(this, "sort", "Sort", OpenSortDialog),
                new(this, "format_quote", "Copy reference", CopyReference),
                new(this, "mdi:mdi-link-variant", "Copy link", CopyLink),
                new(this, "space_dashboard", DefaultTemplateText, SetDefaultTemplateAsync, ()=>SelectedItem.Template),
                new(this, PrivateIcon, PrivateText, MovePrivacy, ()=>privacyMode || showSetPrivacy)
            ];
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            showSetPrivacy = SettingService.Get(s => s.SetPrivacyDiary);
            showIcon = SettingService.Get(s => s.DiaryCardIcon);
            showTags = SettingService.Get(s => s.DiaryCardTags);
            showLocation = SettingService.Get(s => s.DiaryCardLocation);
            options.TimeFormat = SettingService.Get(s => s.DiaryCardTimeFormat);
            urlScheme = SettingService.Get(s => s.UrlScheme);
            options.Markdown = SettingService.Get(s => s.DiaryCardMarkdown);
            options.AutoTitle = SettingService.Get(s => s.DiaryCardDefaultTitle);
            string defaultTemplateIdString = SettingService.Get(s => s.DefaultTemplateId);
            if (Guid.TryParse(defaultTemplateIdString, out var defaultTemplateId))
            {
                options.DefaultTemplateId = defaultTemplateId;
            }

            var diarySort = SettingService.Get(s => s.DiarySort);
            if (SortKeys.Contains(diarySort))
            {
                sortKey = diarySort;
            }
            else
            {
                sortKey = SortKeys.First();
            }

            privacyMode = SettingService.GetTemp(s => s.PrivacyMode);
        }

        protected override List<SortOption<DiaryModel>> GetSortOptionList()
        {
            var sortOptions = base.GetSortOptionList();
            sortOptions.Insert(0, new(it => it.Top, true));
            if (Template)
            {
                var defaultTemplateId = options.DefaultTemplateId;
                sortOptions.Insert(1, new(it => it.Template && defaultTemplateId == it.Id, true));
            }

            return sortOptions;
        }

        private string TopText() => SelectedItem.Top ? "Cancel top" : "Top";

        private string DefaultTemplateText() => options.DefaultTemplateId != SelectedItem.Id ? "Set as default template" : "Cancel default template";

        private string PrivateText() => privacyMode ? "Move out of private mode" : "Move into private mode";

        private string PrivateIcon() => privacyMode ? "lock_open" : "lock";

        private async Task Topping()
        {
            SelectedItem.Top = !SelectedItem.Top;
            SelectedItem.UpdateTime = DateTime.Now;
            await DiaryService.UpdateAsync(SelectedItem, it => new { it.Top, it.UpdateTime });
            await InternalRefreshDataAsync();
        }

        private void Delete()
        {
            showDelete = true;
            InvokeAsync(StateHasChanged);
        }

        private async Task Copy()
        {
            var text = SelectedItem.CreateCopyContent();
            await PlatformIntegration.SetClipboardAsync(text);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private async Task OpenTagDialog()
        {
            SelectedTags = await DiaryService.GetTagsAsync(SelectedItem.Id);
            showSelectTag = true;
            await InvokeAsync(StateHasChanged);
        }

        private async Task MovePrivacy()
        {
            await DiaryService.MovePrivacyDiaryAsync(SelectedItem, !privacyMode);
            await InternalRefreshDataAsync();
            if (privacyMode)
            {
                await AlertService.SuccessAsync(I18n.T("Moved out of private mode"));
            }
            else
            {
                await AlertService.SuccessAsync(I18n.T("Moved into private mode"));
            }
        }

        private async Task Export()
        {
            var newDiary = await DiaryService.FindAsync(SelectedItem.Id);
            exportDiaries = [newDiary];
            showExport = true;
            await InvokeAsync(StateHasChanged);
        }

        private async Task ConfirmDelete()
        {
            showDelete = false;
            bool flag = await DiaryService.DeleteAsync(SelectedItem);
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

        private async Task SaveSelectTags()
        {
            SelectedItem.UpdateTime = DateTime.Now;
            await DiaryService.UpdateTagsAsync(SelectedItem);
            await InternalRefreshDataAsync();
        }

        private async Task SortChanged(string value)
        {
            await SettingService.SetAsync(s => s.DiarySort, value);
            await InternalRefreshDataAsync();
        }

        private async Task CopyReference()
        {
            var text = SelectedItem.GetReferenceText(I18n, urlScheme);
            await PlatformIntegration.SetClipboardAsync(text);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private async Task CopyLink()
        {
            string text;
            if (PlatformIntegration.CurrentPlatform.OS == AppOperatingSystem.Browser)
            {
                text = NavigationManager.ToAbsoluteUri($"read/{SelectedItem.Id}").ToString();
            }
            else
            {
                text = $"{urlScheme}://read/{SelectedItem.Id}";
            }

            await PlatformIntegration.SetClipboardAsync(text);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private async void ClickCard(DiaryModel diary)
        {
            if (OnClick.HasDelegate)
            {
                await OnClick.InvokeAsync(diary);
            }
            else
            {
                To($"read/{diary.Id}");
            }
        }

        private async Task SetDefaultTemplateAsync()
        {
            if (options.DefaultTemplateId == SelectedItem.Id)
            {
                options.DefaultTemplateId = null;
                await SettingService.RemoveAsync(it => it.DefaultTemplateId);
            }
            else
            {
                options.DefaultTemplateId = SelectedItem.Id;
                await SettingService.SetAsync(it => it.DefaultTemplateId, options.DefaultTemplateId.ToString());
            }

            if (Template)
            {
                await InternalRefreshDataAsync();
            }
        }
    }
}
