using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class WritePage : ImportantComponentBase
    {
        private bool showMenu;
        private bool showSelectTag;
        private bool showWeather;
        private bool showMood;
        private bool showLocation;
        private bool showDate;
        private bool showTime;
        private bool showTemplate;
        private bool enableTitle;
        private bool enableMarkdown = true;
        private bool overlay;
        private bool autofocus = true;
        private bool launchActivation;
        private bool showIconText;
        private bool showOtherInfo;
        private bool outline;
        private bool rightOutline;
        private bool showMobileOutline = false;
        private int editAutoSave;
        private UseTemplateKind useTemplateMethod;
        private bool selectTemplateWhenCreate;
        private bool showReference;
        private string? diaryTimeFormat;
        private Guid? defaultTemplateId;
        private string? diaryInsertTimeFormat;
        private string? urlScheme;
        private int wordCount;
        private readonly SemaphoreSlim saveLock = new(1, 1);
        private PeriodicTimer? timer;
        private Task? timerTask;
        private bool initialized;
        private bool appStopped;
        private bool leaving;
        private bool disposing;
        private ElementReference outlineElement;
        private MarkdownEditor markdownEditor = default!;
        private TextareaEdit textareaEdit = default!;
        private List<EntryListItem> menuItems = [];
        private DiaryEditMode diaryEditMode = DiaryEditMode.Add;

        private DiaryModel diary = new()
        {
            Tags = [],
            Resources = []
        };

        private List<TagModel> tags = [];

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        [Inject]
        private ILogger<WritePage> Logger { get; set; } = default!;

        [Inject]
        private ITagService TagService { get; set; } = default!;

        [Inject]
        private IGlobalConfiguration GlobalConfiguration { get; set; } = default!;

        [Inject]
        private IAppLifecycle AppLifecycle { get; set; } = default!;

        [Inject]
        private IMediaResourceManager MediaResourceManager { get; set; } = default!;

        [Inject]
        private BreakpointService BreakpointService { get; set; } = default!;

        [Inject]
        private MasaBlazor MasaBlazor { get; set; } = default!;

        [SupplyParameterFromQuery]
        private Guid? TagId { get; set; }

        [SupplyParameterFromQuery]
        private Guid? DiaryId { get; set; }

        [SupplyParameterFromQuery]
        private DateOnly? CreateDate { get; set; }

        [SupplyParameterFromQuery]
        private bool Template { get; set; }

        private List<TagModel> SelectedTags
        {
            get => diary.Tags ??= [];
            set => diary.Tags = value;
        }

        private DateOnly SelectedDate
        {
            get => DateOnly.FromDateTime(diary.CreateTime);
            set => diary.CreateTime = value.ToDateTime(SelectedTime);
        }

        private TimeOnly SelectedTime
        {
            get => TimeOnly.FromDateTime(diary.CreateTime);
            set => diary.CreateTime = SelectedDate.ToDateTime(value);
        }

        private string WeatherIcon => GetWeatherIcon(diary.Weather);
        private string MoodIcon => GetMoodIcon(diary.Mood);

        private string WeatherText =>
            string.IsNullOrEmpty(diary.Weather) ? I18n.T("Weather")! : I18n.T(diary.Weather)!;

        private string MoodText =>
            string.IsNullOrEmpty(diary.Mood) ? I18n.T("Mood")! : I18n.T(diary.Mood)!;

        private string LocationText =>
            string.IsNullOrEmpty(diary.Location) ? I18n.T("Location") : diary.Location;

        protected override void OnInitialized()
        {
            base.OnInitialized();

            AppLifecycle.Stopped += LeaveAppSaveDiary;
            AppLifecycle.Resumed += ResumeApp;
            AppLifecycle.Activated += HandleActivated;
            NavigateController.AddHistoryAction(LeavePageSaveDiary);
            BreakpointService.BreakpointChanged += HandleBreakpointChange;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                await InitDiary();
                await InitTags();
                await InitTemplate();

                InitCreateTime();
                StateHasChanged();

                initialized = true;
                StartTimer();
            }
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            disposing = true;
            AppLifecycle.Stopped -= LeaveAppSaveDiary;
            AppLifecycle.Resumed -= ResumeApp;
            AppLifecycle.Activated -= HandleActivated;
            BreakpointService.BreakpointChanged -= HandleBreakpointChange;
            await StopTimerAsync();
            await saveLock.WaitAsync();
            saveLock.Release();

            await base.DisposeAsyncCore();
        }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            menuItems =
            [
                new(this, "title", TitleSwitchText, ()=> SettingChange(nameof(Setting.Title), ref enableTitle)),
                new(this, MarkdownSwitchIcon, MarkdownSwitchText, ()=> SettingChange(nameof(Setting.Markdown), ref enableMarkdown)),
                new(this, "info", OtherInfoSwitchText, ()=> SettingChange(nameof(Setting.OtherInfo), ref showOtherInfo), ()=>BreakpointService.Breakpoint.XsOnly),
                new(this, TemplateSwitchIcon, TemplateSwitchText, ()=> diary.Template = !diary.Template),
                new(this, "format_quote", "Reference diary", ()=> showReference = true),
                new(this, "format_list_bulleted", OutlineText, ()=> SettingChange(nameof(Setting.Outline), ref outline), ()=>BreakpointService.Breakpoint.SmAndDown && enableMarkdown),
            ];
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            enableTitle = SettingService.Get(s => s.Title);
            enableMarkdown = SettingService.Get(s => s.Markdown);
            editAutoSave = SettingService.Get(s => s.EditAutoSave);
            showIconText = SettingService.Get(s => s.DiaryIconText);
            showOtherInfo = SettingService.Get(s => s.OtherInfo);
            useTemplateMethod = (UseTemplateKind)SettingService.Get(it => it.UseTemplateMethod);
            selectTemplateWhenCreate = SettingService.Get(it => it.SelectTemplateWhenCreate);
            outline = SettingService.Get(it => it.Outline);
            rightOutline = SettingService.Get(it => it.RightOutline);
            diaryTimeFormat = SettingService.Get(it => it.DiaryTimeFormat);
            urlScheme = SettingService.Get(s => s.UrlScheme);
            string defaultTemplateIdString = SettingService.Get(s => s.DefaultTemplateId);
            if (Guid.TryParse(defaultTemplateIdString, out var defaultTemplateId))
            {
                this.defaultTemplateId = defaultTemplateId;
            }

            diaryInsertTimeFormat = SettingService.Get(it => it.DiaryInsertTimeFormat);
        }

        private string TitleSwitchText() => enableTitle ? "Close title" : "Open title";

        private string MarkdownSwitchText() => enableMarkdown ? "Text mode" : "Markdown mode";

        private string MarkdownSwitchIcon() => enableMarkdown ? "description" : "markdown";

        private string OtherInfoSwitchText() => showOtherInfo ? "Hide other information" : "Display other information";

        private string TemplateSwitchText() => diary.Template ? "Switch to Diary" : "Switch to Template";

        private string TemplateSwitchIcon() => diary.Template ? "book" : "space_dashboard";

        private string OutlineText() => outline ? "Hide outline" : "Display outline";

        private async Task InitTags()
        {
            tags = await TagService.QueryAsync();

            if (DiaryId is not null || TagId is not Guid tagId)
            {
                return;
            }

            var tag = tags.Find(it => it.Id == tagId);
            if (tag is null)
            {
                return;
            }

            SelectedTags.Add(tag);
        }

        private async Task InitDiary()
        {
            if (DiaryId is not Guid diaryId)
            {
                return;
            }

            diaryEditMode = DiaryEditMode.Update;
            var diary = await DiaryService.FindAsync(diaryId);
            if (diary is null)
            {
                return;
            }

            this.diary = diary;
            UpdateWordCount();
        }

        private void InitCreateTime()
        {
            if (DiaryId is not null || CreateDate is not DateOnly createDate)
            {
                return;
            }

            SelectedDate = createDate;
        }

        private async Task InitTemplate()
        {
            if (DiaryId is not null)
            {
                return;
            }

            if (Template)
            {
                this.diary.Template = true;
                return;
            }

            if (this.defaultTemplateId is Guid defaultTemplateId)
            {
                var template = await DiaryService.FindAsync(defaultTemplateId);
                if (template is not null && template.Template)
                {
                    await UseTemplate(template, UseTemplateKind.Cover);
                    return;
                }
            }

            if (selectTemplateWhenCreate)
            {
                showTemplate = true;
                autofocus = false;
            }
        }

        private void RemoveSelectedTag(TagModel tag)
        {
            SelectedTags.Remove(tag);
        }

        private void LeaveAppSaveDiary()
        {
            _ = RunBackgroundAsync(async () =>
            {
                appStopped = true;
                await StopTimerAsync();
                if (initialized && !leaving && !disposing)
                {
                    await SaveDiaryAsync(true);
                }
            }, "save diary when app stops");
        }

        private async Task<bool> LeavePageSaveDiary()
        {
            leaving = true;
            bool saved = false;
            try
            {
                await StopTimerAsync();
                saved = await SaveDiaryAsync();
                if (!saved)
                {
                    return true;
                }

                NavigateController.RemoveHistoryAction(LeavePageSaveDiary);
                return false;
            }
            finally
            {
                if (!saved)
                {
                    leaving = false;
                    StartTimer();
                }
            }
        }

        private void ResumeApp()
        {
            _ = RunBackgroundAsync(() =>
            {
                appStopped = false;
                StartTimer();
                return Task.CompletedTask;
            }, "resume diary autosave");
        }

        private async Task<bool> SaveDiaryAsync(bool background = false)
        {
            await saveLock.WaitAsync();
            try
            {
                if (background && (leaving || disposing))
                {
                    return true;
                }

                return await SaveDiaryCoreAsync(background);
            }
            finally
            {
                saveLock.Release();
            }
        }

        private async Task<bool> SaveDiaryCoreAsync(bool background)
        {
            if (enableMarkdown)
            {
                if (!background)
                {
                    overlay = true;
                    await InvokeAsync(StateHasChanged);
                }

                try
                {
                    // https://github.com/Vanessa219/vditor/issues/1307
                    // https://github.com/Vanessa219/vditor/issues/574
                    await Task.Delay(120);
                    diary.Content = await markdownEditor.GetValueAsync();
                }
                finally
                {
                    if (!background)
                    {
                        overlay = false;
                        await InvokeAsync(StateHasChanged);
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(diary.Content))
            {
                if (diaryEditMode == DiaryEditMode.Update)
                {
                    if (await DiaryService.DeleteAsync(diary))
                    {
                        diaryEditMode = DiaryEditMode.Add;
                    }
                    else
                    {
                        await AlertService.ErrorAsync(I18n.T("Delete failed"));
                        return false;
                    }
                }

                return true;
            }

            diary.Resources = MediaResourceManager.GetDiaryResources(diary.Content);
            diary.UpdateTime = DateTime.Now;
            if (diaryEditMode == DiaryEditMode.Add)
            {
                bool isSuccess = await DiaryService.AddAsync(diary);

                if (!isSuccess)
                {
                    await AlertService.ErrorAsync(I18n.T("Add failed"));
                    return false;
                }

                diaryEditMode = DiaryEditMode.Update;
                await HandleAchievements(background, DiaryEditMode.Add);
            }
            else
            {
                bool isSuccess = await DiaryService.UpdateIncludesAsync(diary);
                if (!isSuccess)
                {
                    await AlertService.ErrorAsync(I18n.T("Change failed"));
                    return false;
                }

                await HandleAchievements(background, DiaryEditMode.Update);
            }

            return true;
        }

        private void HandleBreakpointChange(object? sender, BreakpointChangedEventArgs e)
        {
            StateHasChanged();
        }

        private string GetWeatherIcon(string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return "sunny";
            }

            return GlobalConfiguration.GetWeatherIcon(key);
        }

        private string GetMoodIcon(string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return "mdi:mdi-emoticon-happy-outline";
            }

            return GlobalConfiguration.GetMoodIcon(key);
        }

        private void UpdateWordCount()
        {
            wordCount = diary.GetWordCount();
        }

        private async Task HandleAchievements(bool background, DiaryEditMode diaryEditMode)
        {
            List<string> messages = [];
            if (diaryEditMode == DiaryEditMode.Add)
            {
                var messages1 = await AchievementService.UpdateUserState(Achievement.Diary);
                messages.AddRange(messages1);
            }

            if (!background)
            {
                var alldiaries = await DiaryService.QueryDiariesAsync();
                var wordCount = alldiaries.GetWordCount();
                var messages2 = await AchievementService.UpdateUserState(Achievement.Word, wordCount);
                messages.AddRange(messages2);
                await AlertAchievements(messages);
            }
        }

        private Task SettingChange(string key, ref bool value)
        {
            value = !value;
            return SettingService.SetAsync(key, value);
        }

        private async Task InsertTimestamp()
        {
            string dateTimeNow = DateTime.Now.ToString(diaryInsertTimeFormat);
            await InsertValueAsync(dateTimeNow);
        }

        private async Task InsertValueAsync(string value)
        {
            if (enableMarkdown)
            {
                await markdownEditor.InsertValueAsync(value);
            }
            else
            {
                await textareaEdit.InsertValueAsync(value);
            }
        }

        private void StartTimer()
        {
            if (!initialized || appStopped || leaving || disposing || editAutoSave <= 0 || timer is not null)
            {
                return;
            }

            var newTimer = new PeriodicTimer(TimeSpan.FromSeconds(editAutoSave));
            timer = newTimer;
            timerTask = RunBackgroundAsync(() => RunTimerAsync(newTimer), "autosave diary");
        }

        private async Task RunTimerAsync(PeriodicTimer currentTimer)
        {
            try
            {
                while (await currentTimer.WaitForNextTickAsync())
                {
                    try
                    {
                        await SaveDiaryAsync(true);
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Failed to autosave diary");
                    }
                }
            }
            finally
            {
                if (ReferenceEquals(timer, currentTimer))
                {
                    timer = null;
                    currentTimer.Dispose();
                }
            }
        }

        private async Task StopTimerAsync()
        {
            var currentTimer = timer;
            var currentTask = timerTask;
            timer = null;
            timerTask = null;
            currentTimer?.Dispose();
            if (currentTask is not null)
            {
                await currentTask;
            }
        }

        private async Task RunBackgroundAsync(Func<Task> action, string operation)
        {
            try
            {
                await InvokeAsync(async () =>
                {
                    if (!disposing)
                    {
                        await action();
                    }
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to {Operation}", operation);
            }
        }

        private async Task HandleAppActivation()
        {
            if (launchActivation)
            {
                return;
            }

            launchActivation = true;
            var args = AppLifecycle.ActivationArguments;
            await HandleActivatedAsync(args);
            AppLifecycle.ActivationArguments = null;
        }

        private void HandleActivated(ActivationArguments? args)
        {
            _ = RunBackgroundAsync(() => HandleActivatedAsync(args), "handle app activation");
        }

        private async Task HandleActivatedAsync(ActivationArguments? args)
        {
            if (args is null || args.Data is null)
            {
                return;
            }

            if (args.Kind == AppActivationKind.Share)
            {
                await HandleShare((ShareActivationArguments)args.Data);
            }
        }

        private async Task HandleShare(ShareActivationArguments? args)
        {
            if (args is null || args.Data is null)
            {
                return;
            }

            AlertService.StartLoading();

            try
            {
                string? insertContent = null;
                if (args.Kind == ShareActivationKind.Text)
                {
                    insertContent = args.Data as string;
                }
                else if (args.Kind == ShareActivationKind.FilePaths)
                {
                    var filePaths = (List<string?>)args.Data;
                    insertContent = await MediaResourceManager.CreateMediaFilesInsertContentAsync(filePaths);
                }

                if (insertContent is not null)
                {
                    await InsertValueAsync(insertContent);
                }
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private Task UseTemplate(DiaryModel template)
            => UseTemplate(template, this.useTemplateMethod);

        private async Task UseTemplate(DiaryModel template, UseTemplateKind useTemplateMethod)
        {
            showTemplate = false;

            if (useTemplateMethod == UseTemplateKind.Cover)
            {
                diary.Title = template.Title;
                diary.Content = template.Content;
                diary.Weather = template.Weather;
                diary.Mood = template.Mood;
                diary.Location = template.Location;
                diary.Tags = [.. template.Tags ?? []];
            }
            else if (useTemplateMethod == UseTemplateKind.Insert)
            {
                if (!string.IsNullOrEmpty(template.Content))
                {
                    await InsertValueAsync(template.Content);
                }

                diary.Tags = (diary.Tags ?? []).Union(template.Tags ?? []).ToList();
            }
        }

        private void HandleBreakpointChange(object? sender, MyBreakpointChangedEventArgs e)
        {
            _ = RunBackgroundAsync(() =>
            {
                StateHasChanged();
                return Task.CompletedTask;
            }, "update diary layout");
        }

        private async Task InsertReferenceAsync(DiaryModel value)
        {
            showReference = false;
            var text = value.GetReferenceText(I18n, urlScheme);
            await InsertValueAsync(text);
        }

        private void HandleDiaryContentChanged(string value)
        {
            diary.Content = value;
            UpdateWordCount();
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
    }
}
