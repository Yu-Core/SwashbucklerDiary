using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class FileBrowsePage : ImportantComponentBase
    {
        private readonly List<TabListItem> tabListItems =
        [
            new("image","Image","image"),
            new("mdi:mdi-music","Audio","audio"),
            new("mdi:mdi-movie-open-outline","Video","video"),
        ];

        private bool showDelete;

        private bool showMenu;

        private bool showExport;

        private StringNumber tab = 0;

        private List<ResourceModel> imageResources = [];

        private List<ResourceModel> audioResources = [];

        private List<ResourceModel> videoResources = [];

        private List<EntryListItem> menuItems = [];

        [Inject]
        protected IResourceService ResourceService { get; set; } = default!;

        [Inject]
        private IDiaryFileManager DiaryFileManager { get; set; } = default!;

        [Inject]
        private ILogger<FileBrowsePage> Logger { get; set; } = default!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                await UpdateResourcesAsync();
                StateHasChanged();
            }
        }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            menuItems =
            [
                new(this, "mdi:mdi-delete-outline", "Delete unused files", () => showDelete = true),
                new(this, "file_export", "Export files", () => showExport = true)
            ];
        }

        protected override async Task OnResume()
        {
            await UpdateResourcesAsync();
            await base.OnResume();
        }

        private async Task UpdateResourcesAsync()
        {
            var resources = await ResourceService.QueryAsync();
            imageResources = resources.Where(it => it.ResourceType == MediaResource.Image).ToList();
            audioResources = resources.Where(it => it.ResourceType == MediaResource.Audio).ToList();
            videoResources = resources.Where(it => it.ResourceType == MediaResource.Video).ToList();
        }

        private async Task DeleteUnusedResources()
        {
            showDelete = false;
            StateHasChanged();

            AlertService.StartLoading();

            try
            {
                await ResourceService.DeleteAllUnusedResourcesWithFilesAsync();
                await UpdateResourcesAsync();
                await AlertService.SuccessAsync(I18n.T("Delete successfully"));
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private async Task Export(List<MediaResource> resourceKinds)
        {
            showExport = false;

            var permission = await PlatformIntegration.TryStorageWritePermission();
            if (!permission)
            {
                await AlertService.InfoAsync(I18n.T("Please grant permission for storage writing"));
                return;
            }

            AlertService.StartLoading();
            try
            {
                var resources = await ResourceService.QueryAsync(it => resourceKinds.Contains(it.ResourceType));
                if (resources.Count == 0)
                {
                    await AlertService.InfoAsync(I18n.T("No file"));
                    return;
                }

                var path = await DiaryFileManager.ExportResourceFileAsync(resources);
                if (!string.IsNullOrEmpty(path))
                {
                    bool flag = await PlatformIntegration.SaveFileAsync(path);
                    if (flag)
                    {
                        await AlertService.SuccessAsync(I18n.T("Export successfully"));
                        await HandleAchievements(Achievement.Export);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.LogError(e, "Create file wrong");
                await AlertService.ErrorAsync(I18n.T("Export failed"));
            }
            finally
            {
                AlertService.StopLoading();
            }
        }
    }
}
