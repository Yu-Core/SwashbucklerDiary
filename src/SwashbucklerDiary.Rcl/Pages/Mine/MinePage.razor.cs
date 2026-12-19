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
    public partial class MinePage : ImportantComponentBase
    {
        private static readonly Dictionary<string, Theme> themeItems = new()
        {
            { "Follow system", Theme.System },
            { "Light", Theme.Light },
            { "Dark", Theme.Dark },
        };

        private string? language;
        private Theme theme;
        private string? userName;
        private string? sign;
        private string privacyModeEntrancePassword = string.Empty;
        private string? privacyModeEntrancePasswordSalt;
        private string? searchText;
        private bool showLanguage;
        private bool showTheme;
        private bool showFeedback;
        private bool showPreviewImage;
        private bool privacyMode;
        private bool hidePrivacyModeEntrance;
        private bool showprivacyModeEntrancePasswordDialog;
        private MediaResourcePath? avatarResourceInfo;

        private Dictionary<string, int> statisticalData = new()
        {
            { "Diary count", 0 },
            { "Total word count", 0 },
            { "Active days", 0 },
            { "Image count", 0 },
            { "Audio count", 0 },
            { "Video count", 0 },
        };

        private List<EntryListItem> entryLists = [];
        private List<EntryListItem> feedbackTypes = [];
        private Dictionary<string, string> feedbackTypeDatas = [];

        [Inject]
        protected IDiaryService DiaryService { get; set; } = default!;

        [Inject]
        protected IAccessExternal AccessExternal { get; set; } = default!;

        [Inject]
        protected ILogger<MinePage> Logger { get; set; } = default!;

        [Inject]
        protected IThemeService ThemeService { get; set; } = default!;

        [Inject]
        protected IResourceService ResourceService { get; set; } = default!;

        [Inject]
        protected IGlobalConfiguration GlobalConfiguration { get; set; } = default!;

        [Inject]
        private IMediaResourceManager MediaResourceManager { get; set; } = default!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                await UpdateStatisticalDataAsync();

                StateHasChanged();
            }
        }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            entryLists =
            [
                new(this, "mdi:mdi-folder-sync-outline", "Backup", () => To("backups")),
                new(this, "mdi:mdi-export", "Export", () => To("export")),
                new(this, "mdi:mdi-hexagon-slice-3", "Privacy mode", TryToPrivacyMode, ()=>!hidePrivacyModeEntrance || privacyMode),
                new(this, "mdi:mdi-cog-outline", "Setting", () => To("setting")),
                new(this, "language", "Language", () => showLanguage = true),
                new(this, "dark_mode", "Night mode", () => showTheme = true),
                new(this, "trophy", "Achievement", () => To("achievement")),
                new(this, "mdi:mdi-chart-line", "Writing charts", () => To("writingCharts")),
                new(this, "location_on", "Location", () => To("location")),
                new(this, "build", "Fix Tool", () => To("fixTool")),
                new(this, "mail", "Contact us", () => showFeedback = true),
                new(this, "info", "About", () => To("about")),
            ];
            feedbackTypes =
            [
                new(this, "mail", "Email", SendMail),
                new(this, "mdi:mdi-github", "Github", ToGithub),
                new(this, "mdi:mdi-qqchat", "QQ Group", OpenQQGroup),
            ];
        }

        protected override async Task InitializeDefaultsAsync()
        {
            await base.InitializeDefaultsAsync();

            feedbackTypeDatas = await StaticWebAssets.ReadRclJsonAsync<Dictionary<string, string>>("json/feedback-type/feedback-type.json");
        }

        protected override async Task OnResume()
        {
            await UpdateStatisticalDataAsync();
            await base.OnResume();
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            language = SettingService.Get(s => s.Language);
            userName = SettingService.Get(s => s.NickName, null);
            sign = SettingService.Get(s => s.Sign, null);
            theme = (Theme)SettingService.Get(s => s.Theme);
            string? avatar = SettingService.Get(s => s.Avatar);
            avatarResourceInfo = MediaResourceManager.ToMediaResourcePath(NavigationManager, avatar);
            privacyMode = SettingService.GetTemp(s => s.PrivacyMode);
            hidePrivacyModeEntrance = SettingService.Get(s => s.HidePrivacyModeEntrance);
            privacyModeEntrancePassword = SettingService.Get(s => s.PrivacyModeEntrancePassword);
            privacyModeEntrancePasswordSalt = SettingService.Get(s => s.PrivacyModeEntrancePasswordSalt);
        }

        private async Task LanguageChanged(string value)
        {
            I18n.SetCulture(new(value));
            await SettingService.SetAsync(s => s.Language, value);
        }

        private async Task SendMail()
        {
            var mail = feedbackTypeDatas["Email"];
            try
            {
                bool isSuccess = await PlatformIntegration.SendEmail(I18n.T("Swashbuckler diary feedback"), null, [mail]);
                if (isSuccess)
                {
                    return;
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, "SendMailFail");
            }

            await PlatformIntegration.SetClipboardAsync(mail);
            await AlertService.SuccessAsync(I18n.T("The email address has been copied to the clipboard."));
        }

        private async Task ToGithub()
        {
            var githubUrl = feedbackTypeDatas["Github"];
            await PlatformIntegration.OpenBrowser(githubUrl);
        }

        private async Task ThemeChanged(Theme value)
        {
            ThemeService.SetTheme(value);
            await SettingService.SetAsync(s => s.Theme, (int)value);
        }

        private async Task OpenQQGroup()
        {
            try
            {
                bool isSuccess = await AccessExternal.JoinQQGroup();
                if (isSuccess)
                {
                    return;
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, "JoinQQGroupError");
            }

            var qqGroup = feedbackTypeDatas["QQ Group"];
            await PlatformIntegration.SetClipboardAsync(qqGroup);
            await AlertService.SuccessAsync(I18n.T("The QQ group number has been copied to the clipboard."));
        }

        private void Search()
        {
            string? value = searchText;
            searchText = null;
            string? queryParameters = string.IsNullOrWhiteSpace(value) ? null : $"?query={value}";
            To($"searchAppFeatures{queryParameters}");
        }

        private async Task UpdateStatisticalDataAsync()
        {
            await UpdateDiaryStatisticalDataAsync();
            await UpdateResourceStatisticalDataAsync();
        }

        private async Task UpdateDiaryStatisticalDataAsync()
        {
            var diries = await DiaryService.QueryDiariesAsync();
            statisticalData["Diary count"] = diries.Count;
            statisticalData["Total word count"] = diries.GetWordCount();
            statisticalData["Active days"] = diries.Select(it => DateOnly.FromDateTime(it.CreateTime)).Distinct().Count();
        }

        private async Task UpdateResourceStatisticalDataAsync()
        {
            var resources = await ResourceService.QueryAsync();
            statisticalData["Image count"] = resources.Count(it => it.ResourceType == MediaResource.Image);
            statisticalData["Audio count"] = resources.Count(it => it.ResourceType == MediaResource.Audio);
            statisticalData["Video count"] = resources.Count(it => it.ResourceType == MediaResource.Video);
        }

        private void TryToPrivacyMode()
        {
            if (privacyMode || string.IsNullOrEmpty(privacyModeEntrancePassword))
            {
                ToPrivacyMode();
            }
            else
            {
                showprivacyModeEntrancePasswordDialog = true;
            }
        }

        private void ToPrivacyMode()
        {
            SettingService.SetTemp(s => s.AllowEnterPrivacyMode, true);
            To("privacyMode");
        }

        private async Task InputPassword(string value)
        {
            showprivacyModeEntrancePasswordDialog = false;
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            bool isSuccess;

            string? salt = privacyModeEntrancePasswordSalt;
            if (string.IsNullOrEmpty(salt))
            {
                // Compatible with old versions
                salt = nameof(Setting.PrivacyModeEntrancePassword);
                isSuccess = privacyModeEntrancePassword == (value + salt).MD5Encrytp32();
            }
            else
            {
                isSuccess = PasswordHasher.VerifyPassword(value, privacyModeEntrancePassword, salt);
            }

            if (!isSuccess)
            {
                await AlertService.ErrorAsync(I18n.T("Password error"));
                return;
            }

            ToPrivacyMode();
        }
    }
}
