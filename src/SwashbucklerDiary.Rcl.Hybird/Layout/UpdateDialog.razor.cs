using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Layout;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Hybird.Layout
{
    public partial class UpdateDialog : UpdateDialogBase
    {
        private const string githubReleasesUrl = "https://github.com/Yu-Core/SwashbucklerDiary/releases";
        private const string ChinaMobileCloudDiskUrl = "https://yun.139.com/shareweb/#/w/i/2u8omYzvLhqdo";
        private const string ChinaMobileCloudDiskExtractCode = "3dgn";
        private bool showUpdateMethodDialog;
        private bool showChinaMobileCloudDiskDialog;
        private List<EntryListItem<UpdateMethod>> updateMethodItems = [];

        [Inject]
        private IPlatformIntegration PlatformIntegration { get; set; } = default!;

        [Inject]
        private IAccessExternal AccessExternal { get; set; } = default!;

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            updateMethodItems =
            [
                new(this, "store", "App store", ToUpdate, UpdateMethod.AppStore, PlatformIntegration.CurrentPlatform.IsInAppStore),
                new(this, "mdi:mdi-github", "Github releases", ToUpdate, UpdateMethod.GithubReleases),
                new(this, "cloud", "China Mobile Cloud Disk", ToUpdate, UpdateMethod.ChinaMobileCloudDisk)
            ];
        }

        protected override Task ToUpdate()
        {
            showUpdateMethodDialog = true;
            return Task.CompletedTask;
        }

        private async Task ToUpdate(UpdateMethod updateMethod)
        {
            switch (updateMethod)
            {
                case UpdateMethod.AskEveryTime:
                    break;
                case UpdateMethod.AppStore:
                    await ToAppStore();
                    break;
                case UpdateMethod.GithubReleases:
                    await ToGithubReleases();
                    break;
                case UpdateMethod.ChinaMobileCloudDisk:
                    await CopyChinaMobileCloudDisk();
                    break;
                default:
                    break;
            }
        }

        private async Task ToAppStore()
        {
            showUpdateMethodDialog = false;
            bool flag = await AccessExternal.OpenAppStoreAppDetails();
            if (!flag)
            {
                await AlertService.ErrorAsync(I18n.T("Failed to open the application store"));
            }
        }

        private async Task ToGithubReleases()
        {
            showUpdateMethodDialog = false;
            await PlatformIntegration.OpenBrowser(githubReleasesUrl);
        }

        private async Task CopyChinaMobileCloudDisk()
        {
            showUpdateMethodDialog = false;
            await PlatformIntegration.SetClipboardAsync(ChinaMobileCloudDiskExtractCode);
            showChinaMobileCloudDiskDialog = true;
        }

        private async Task ToChinaMobileCloudDisk()
        {
            showChinaMobileCloudDiskDialog = false;
            await PlatformIntegration.OpenBrowser(ChinaMobileCloudDiskUrl);
        }
    }
}