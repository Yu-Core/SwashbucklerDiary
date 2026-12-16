using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class FixToolPage
    {
        private List<EntryListItem> entryLists = [];

        [Inject]
        private IDiaryFileManager DiaryFileManager { get; set; } = default!;

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            entryLists =
            [
                new(this, "", "Fix early images not displaying", "This situation may occur with diaries before version 0.65.5", FixEarlyImagesNotDisplay),
                new(this, "", "Fix privacy mode diary to display in normal mode", "This situation may occur with diaries before version 1.3.9", FixPrivacyModeDisplayError),
                new(this, "", "Fix audio and video files not being recorded", "This situation only occurs when adding diaries containing audio and video files in version 1.25.9", FixAudioVdieoRecord),
                new(this, "", "Align the old version diary reference link with the new version", "Before version 1.33.9, diaries that have inserted diary references may experience this situation. Of course, the old version diary citation link can still work", FixDiaryReferenceLink),
                new(this, "", "Fix media files not recorded after diary merge", "Before version 1.33.9, diaries that used merged diaries may experience this situation", FixMediaFileRecordAfterDiaryMerged),
            ];
        }

        private async Task FixEarlyImagesNotDisplay()
        {
            AlertService.StartLoading("Fixing in progress");
            try
            {
                await DiaryFileManager.AllUseNewResourceUriAsync();
                await AlertService.SuccessAsync("Fix completed");
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private async Task FixPrivacyModeDisplayError()
        {
            AlertService.StartLoading(I18n.T("Fixing in progress"));
            try
            {
                await DiaryService.MovePrivacyDiariesAsync();
                await AlertService.SuccessAsync(I18n.T("Fix completed"));
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private async Task FixAudioVdieoRecord()
        {
            AlertService.StartLoading(I18n.T("Fixing in progress"));
            try
            {
                await DiaryFileManager.UpdateAllDiariesResourcesAsync();
                await AlertService.SuccessAsync(I18n.T("Fix completed"));
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private async Task FixDiaryReferenceLink()
        {
            AlertService.StartLoading(I18n.T("Fixing in progress"));
            try
            {
                await DiaryFileManager.AllUseNewDiaryReferenceLinkAsync();
                await AlertService.SuccessAsync(I18n.T("Fix completed"));
            }
            finally
            {
                AlertService.StopLoading();
            }
        }

        private async Task FixMediaFileRecordAfterDiaryMerged()
        {
            AlertService.StartLoading(I18n.T("Fixing in progress"));
            try
            {
                await DiaryFileManager.UpdateAllDiariesResourcesAsync();
                await AlertService.SuccessAsync(I18n.T("Fix completed"));
            }
            finally
            {
                AlertService.StopLoading();
            }
        }
    }
}