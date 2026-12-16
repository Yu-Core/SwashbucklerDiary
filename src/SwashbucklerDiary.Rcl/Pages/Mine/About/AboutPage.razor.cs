using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class AboutPage : ImportantComponentBase
    {
        private readonly string recordNumber = "辽ICP备2023009191号-2A";

        private bool showSourceCode;

        private List<EntryListItem> codeSourceListItems = [];

        private List<EntryListItem> entryLists = [];

        [Inject]
        private IAccessExternal AccessExternal { get; set; } = default!;

        [Inject]
        private ILogger<AboutPage> Logger { get; set; } = default!;

        [Inject]
        private IVersionUpdataManager VersionUpdataManager { get; set; } = default!;

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            entryLists =
            [
                new(this, "auto_stories", "View source", () => showSourceCode = true),
                new(this, "mdi:mdi-file-document-multiple-outline", "User agreement", () => To("user-agreement")),
                new(this, "lock", "Privacy policy", () => To("privacy-policy")),
                new(this, "update", "Check for updates", CheckForUpdates),
                new(this, "mdi:mdi-xml", "Open source related", () => To("relatedOSP")),
                new(this, "mdi:mdi-file-document-edit-outline", "Log file", () => To("log")),
                new(this, "star", "Give a good review", OpenAppDetails),
                new(this, "volunteer_activism", "Sponsor us", () => To("sponsor")),
            ];
        }

        protected override async Task InitializeDefaultsAsync()
        {
            await base.InitializeDefaultsAsync();

            var codeSources = await StaticWebAssets.ReadRclJsonAsync<List<CodeSource>>("json/code-source/code-source.json");
            codeSourceListItems = codeSources.Select(it => new EntryListItem(this, it.Icon ?? string.Empty, it.Name ?? string.Empty, () => ViewSourceCode(it.Url))).ToList();
        }

        private string AppVersion => PlatformIntegration.AppVersionString;

        private async Task ViewSourceCode(string? url)
        {
            await PlatformIntegration.OpenBrowser(url);
            await HandleAchievements(Achievement.SourceCode);
        }

        private async Task OpenAppDetails()
        {
            bool flag = await AccessExternal.OpenAppStoreAppDetails();
            if (!flag)
            {
                await AlertService.ErrorAsync(I18n.T("Failed to open the application store"));
            }
        }

        private void CheckForUpdates()
        {
            VersionUpdataManager.CheckUpdates();
        }

        private async Task CopyRecordNumber()
        {
            await PlatformIntegration.SetClipboardAsync(recordNumber);
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }
    }
}
