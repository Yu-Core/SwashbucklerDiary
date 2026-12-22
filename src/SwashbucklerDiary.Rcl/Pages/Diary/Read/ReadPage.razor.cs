using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using SqlSugar;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class ReadPage : ImportantComponentBase
    {
        private readonly string scrollContainerId = $"scroll-container-{Guid.NewGuid():N}";
        private readonly string highlightSearchContainerClass = $"search-{Guid.NewGuid():N}";
        private readonly string screenshotClass = $"screenshot-{Guid.NewGuid():N}";

        private bool showDelete;
        private bool showMenu;
        private bool showShare;
        private bool showExport;
        private bool enableMarkdown;
        private bool showSetPrivacy;
        private bool showHighlightSearch;
        private bool showMobileOutline = false;
        private bool showReferencedSituation;
        private bool showOtherInfo;
        private bool showTagUsedSituation;
        private bool privacyMode;
        private bool firstLineIndent;
        private bool taskListLineThrough;
        private bool outline;
        private bool rightOutline;
        private bool imageLazy;
        private bool afterFirstQuery;
        private bool highlightSearchAutofocus = true;
        private string? search;
        private string scrollContainerSelector = string.Empty;
        private string? urlScheme;
        private string? diaryTimeFormat;
        private int wordCount = 0;
        private Guid? defaultTemplateId;
        private DiaryModel diary = new();
        private MarkdownPreview? markdownPreview;
        private ElementReference outlineElement;
        private List<EntryListItem> menuItems = [];
        private List<EntryListItem> shareItems = [];
        private List<DiaryModel> exportDiaries = [];

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        [Inject]
        private IGlobalConfiguration GlobalConfiguration { get; set; } = default!;

        [Inject]
        private IScreenshot ScreenshotService { get; set; } = default!;

        [Inject]
        private ILogger<ReadPage> Logger { get; set; } = default!;

        [Inject]
        private BreakpointService BreakpointService { get; set; } = default!;

        [Inject]
        private MasaBlazor MasaBlazor { get; set; } = default!;

        [Parameter]
        public Guid Id { get; set; }

        [SupplyParameterFromQuery]
        public string? Query { get; set; }

        private List<TagModel> Tags => diary.Tags ?? [];
        private TagModel? SelectedTag { get; set; }
        private bool IsTop => diary.Top;
        private bool IsPrivate => privacyMode;
        private bool ShowTitle => !string.IsNullOrEmpty(diary.Title);
        private bool ShowWeather => !string.IsNullOrEmpty(diary.Weather);
        private bool ShowMood => !string.IsNullOrEmpty(diary.Mood);
        private bool ShowLocation => !string.IsNullOrEmpty(diary.Location);
        private bool ShowAppBar => !showHighlightSearch;
        private string? WeatherIcon => GlobalConfiguration.GetWeatherIcon(diary.Weather!);
        private string? MoodIcon => GlobalConfiguration.GetMoodIcon(diary.Mood!);
        private string? WeatherText => I18n.T(diary.Weather);
        private string? MoodText => I18n.T(diary.Mood);
        private string? LocationText => diary.Location;

        protected override void OnInitialized()
        {
            base.OnInitialized();

            BreakpointService.BreakpointChanged += HandleBreakpointChange;
            NavigateController.AddHistoryAction(LeavePageCloseSearch);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                await UpdateDiary();
                StateHasChanged();
                if (!enableMarkdown)
                {
                    await HandleFirstQuery();
                }
            }
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            await base.DisposeAsyncCore();

            BreakpointService.BreakpointChanged -= HandleBreakpointChange;
            NavigateController.RemoveHistoryAction(LeavePageCloseSearch);
        }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            scrollContainerSelector = $"#{scrollContainerId}";
            menuItems =
            [
                new(this, "content_copy", "Copy", OnCopy),
                new(this, "vertical_align_top", TopText, OnTopping),
                new(this, "mdi:mdi-export", "Export", OpenExportDialog),
                new(this, MarkdownIcon, MarkdownText, ()=> SettingChange(nameof(Setting.Markdown), ref enableMarkdown)),
                new(this, "info", OtherInfoSwitchText, ()=> SettingChange(nameof(Setting.OtherInfo), ref showOtherInfo), ()=>BreakpointService.Breakpoint.XsOnly),
                new(this, "format_quote", "Copy reference", CopyReference),
                new(this, "mdi:mdi-link-variant", "Copy link", CopyExternalLink),
                new(this, "quick_reference_all", "Look up", OpenSearch),
                new(this, "file_export", "Referenced situation", ReferencedSituation),
                new(this, "format_list_bulleted", OutlineText, ()=> SettingChange(nameof(Setting.Outline), ref outline), ()=>BreakpointService.Breakpoint.SmAndDown && enableMarkdown),
                new(this, "space_dashboard", DefaultTemplateText, SetDefaultTemplateAsync, ()=>diary.Template),
                new(this, PrivateIcon, PrivateText, DiaryPrivacyChanged,()=>privacyMode || showSetPrivacy)
            ];
            shareItems =
            [
                new(this, "description", "Text sharing", ShareText),
                new(this, "image", "Photo sharing", ShareImage),
            ];
        }

        protected override async Task OnResume()
        {
            await base.OnResume();
            await UpdateDiary();
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            enableMarkdown = SettingService.Get(s => s.Markdown);
            showSetPrivacy = SettingService.Get(s => s.SetPrivacyDiary);
            firstLineIndent = SettingService.Get(s => s.FirstLineIndent);
            taskListLineThrough = SettingService.Get(s => s.TaskListLineThrough);
            outline = SettingService.Get(s => s.Outline);
            rightOutline = SettingService.Get(s => s.RightOutline);
            urlScheme = SettingService.Get(s => s.UrlScheme);
            diaryTimeFormat = SettingService.Get(s => s.DiaryTimeFormat);
            imageLazy = SettingService.Get(s => s.ImageLazy);
            showOtherInfo = SettingService.Get(s => s.OtherInfo);
            string defaultTemplateIdString = SettingService.Get(s => s.DefaultTemplateId);
            if (Guid.TryParse(defaultTemplateIdString, out var defaultTemplateId))
            {
                this.defaultTemplateId = defaultTemplateId;
            }

            privacyMode = SettingService.GetTemp(s => s.PrivacyMode);
        }

        private string TopText() => IsTop ? "Cancel top" : "Top";

        private string MarkdownText() => enableMarkdown ? "Text mode" : "Markdown mode";

        private string MarkdownIcon() => enableMarkdown ? "description" : "markdown";

        private string OutlineText() => outline ? "Hide outline" : "Display outline";

        private string DefaultTemplateText() => defaultTemplateId != diary.Id ? "Set as default template" : "Cancel default template";

        private string PrivateText() => IsPrivate ? "Move out of private mode" : "Move into private mode";

        private string PrivateIcon() => IsPrivate ? "lock_open" : "lock";

        private string OtherInfoSwitchText() => showOtherInfo ? "Hide other information" : "Display other information";

        private async Task UpdateDiary()
        {
            var diary = await DiaryService.FindAsync(Id);
            if (diary is null)
            {
                await NavigateToBack();
                return;
            }

            this.diary = diary;

            UpdateWordCount();
        }

        private async Task HandleDelete()
        {
            showDelete = false;
            bool flag = await DiaryService.DeleteAsync(diary);
            if (flag)
            {
                await AlertService.SuccessAsync(I18n.T("Delete successfully"));
                await NavigateToBack();
            }
            else
            {
                await AlertService.ErrorAsync(I18n.T("Delete failed"));
            }
        }

        private void ToWrite()
        {
            To($"write?DiaryId={Id}", false);
        }

        private async Task OnTopping()
        {
            diary.Top = !diary.Top;
            diary.UpdateTime = DateTime.Now;
            await DiaryService.UpdateAsync(diary, it => new { it.Top, it.UpdateTime });
            StateHasChanged();
        }

        private async Task OnCopy()
        {
            var content = diary.CreateCopyContent();
            await PlatformIntegration.SetClipboardAsync(content);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private async Task ShareText()
        {
            var content = diary.CreateCopyContent();
            await PlatformIntegration.ShareTextAsync(I18n.T("Share"), content);
            await HandleAchievements(Achievement.Share);
        }

        private async Task ShareImage()
        {
            string? filePath;
            AlertService.StartLoading();

            try
            {
                if (enableMarkdown
                    && imageLazy
                    && markdownPreview is not null)
                {
                    await markdownPreview.RenderLazyLoadingImage();
                }

                filePath = await ScreenshotService.CaptureAsync($".{screenshotClass}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Logger.LogError(ex, "The generated file size is too large");
                await AlertService.ErrorAsync(I18n.T("The generated file size is too large"));
                return;
            }
            finally
            {
                AlertService.StopLoading();
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                Logger.LogWarning("Failed to capture diary image for sharing");
                await AlertService.ErrorAsync(I18n.T("Share fail"));
                return;
            }

            if (!File.Exists(filePath))
            {
                Logger.LogWarning("Captured diary image does not exist");
                await AlertService.ErrorAsync(I18n.T("File does not exist"));
                return;
            }

            await PlatformIntegration.ShareFileAsync(I18n.T("Share"), filePath);
            await HandleAchievements(Achievement.Share);
        }

        private Task SettingChange(string key, ref bool value)
        {
            value = !value;
            return SettingService.SetAsync(key, value);
        }

        private async Task DiaryPrivacyChanged()
        {
            await DiaryService.MovePrivacyDiaryAsync(diary, !privacyMode);
            if (privacyMode)
            {
                await AlertService.SuccessAsync(I18n.T("Moved out of private mode"));
            }
            else
            {
                await AlertService.SuccessAsync(I18n.T("Moved into private mode"));
            }
        }

        private void UpdateWordCount()
        {
            wordCount = diary.GetWordCount();
        }

        private async Task OpenExportDialog()
        {
            var diary = await DiaryService.FindAsync(this.diary.Id); ;
            exportDiaries = [diary];
            showExport = true;
            StateHasChanged();
        }

        private async Task CopyReference()
        {
            // NavigationManager.Uri may not contain hash
            var hash = await JS.EvaluateJavascript<string>("decodeURIComponent(window.location.hash)");
            var text = diary.GetReferenceText(I18n, urlScheme, hash);
            await PlatformIntegration.SetClipboardAsync(text);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private async Task CopyExternalLink()
        {
            string text;
            var hash = await JS.EvaluateJavascript<string>("decodeURIComponent(window.location.hash)");
            if (PlatformIntegration.CurrentPlatform.OS == AppOperatingSystem.Browser)
            {
                text = NavigationManager.ToAbsoluteUri($"read/{Id}{hash}").ToString();
            }
            else
            {
                text = $"{urlScheme}://read/{Id}{hash}";
            }

            await PlatformIntegration.SetClipboardAsync(text);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private async Task HandleFirstQuery()
        {
            if (afterFirstQuery) return;
            afterFirstQuery = true;
            if (string.IsNullOrWhiteSpace(Query)) return;

            await Task.Delay(500);
            search = Query;
            highlightSearchAutofocus = false;
            showHighlightSearch = true;
            StateHasChanged();
        }

        private void OpenSearch()
        {
            highlightSearchAutofocus = true;
            showHighlightSearch = true;
        }

        private void CloseSearch()
        {
            showHighlightSearch = false;
            search = null;
        }

        private bool LeavePageCloseSearch()
        {
            if (showHighlightSearch && BreakpointService.Breakpoint.XsOnly)
            {
                InvokeAsync(() =>
                {
                    CloseSearch();
                    StateHasChanged();
                });
                return true;
            }

            return false;
        }

        private async Task ReferencedSituation()
        {
            string referencedText = $"read/{diary.Id}";
            var exist = await DiaryService.AnyAsync(it => (it.Content ?? string.Empty).Contains(referencedText ?? string.Empty, StringComparison.CurrentCultureIgnoreCase));
            if (!exist)
            {
                if (diary.Template)
                {
                    await AlertService.InfoAsync(I18n.T("This template is not referenced"));
                }
                else
                {
                    await AlertService.InfoAsync(I18n.T("This diary is not referenced"));
                }
            }
            else
            {
                showReferencedSituation = true;
            }
        }

        private Expression<Func<DiaryModel, bool>> BuildReferencedSituationExpression()
        {
            string referencedText = $"read/{diary.Id}";
            Expression<Func<DiaryModel, bool>> expression
                = it => (it.Content ?? string.Empty).Contains(referencedText ?? string.Empty, StringComparison.CurrentCultureIgnoreCase);
            return expression;
        }

        private Expression<Func<DiaryModel, bool>> BuildTagUsedSituationExpression()
        {
            var expable = Expressionable.Create<DiaryModel>();
            if (SelectedTag is not null)
            {
                Expression<Func<DiaryModel, bool>> expression
                    = it => it.Tags.Any(t => t.Id == SelectedTag.Id);
                expable.And(expression);
            }

            return expable.ToExpression();
        }

        private async Task SetDefaultTemplateAsync()
        {
            if (defaultTemplateId == diary.Id)
            {
                defaultTemplateId = null;
                await SettingService.RemoveAsync(it => it.DefaultTemplateId);
            }
            else
            {
                defaultTemplateId = diary.Id;
                await SettingService.SetAsync(it => it.DefaultTemplateId, defaultTemplateId.ToString());
            }
        }

        private void HandleBreakpointChange(object? sender, MyBreakpointChangedEventArgs e)
        {
            InvokeAsync(StateHasChanged);
        }

        private async Task OpenCloseOutline()
        {
            if (BreakpointService.Breakpoint.MdAndUp)
            {
                await SettingChange(nameof(Setting.Outline), ref outline);
            }
            else
            {
                showMobileOutline = !showMobileOutline;
            }
        }

        private void OpenTagUsedSituation(TagModel tag)
        {
            SelectedTag = tag;
            showTagUsedSituation = true;
        }
    }
}
