using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class WelcomePage
    {
        private bool showLanguage;

        private bool showAgreement;

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        [Inject]
        private IAppLifecycle AppLifecycle { get; set; } = default!;

        protected override void OnInitialized()
        {
            base.OnInitialized();

            NavigateController.AddHistoryAction(QuitApp);
            UpdateSettings();
        }

        protected override async ValueTask DisposeAsyncCore()
        {
            await base.DisposeAsyncCore();

            NavigateController.RemoveHistoryAction(QuitApp);
        }

        private void UpdateSettings()
        {
            var setLang = SettingService.Get(s => s.FirstSetLanguage);
            var agree = SettingService.Get(s => s.FirstAgree);

            if (setLang && agree)
            {
                NavigateController.RemoveHistoryAction(QuitApp);
                NavigationManager.NavigateTo("", replace: true);
            }
            else
            {
                //如果没选择语言就显示语言弹窗，没同意隐私政策就显示隐私政策弹窗
                showLanguage = !setLang;
                showAgreement = !agree;
            }
        }

        private async Task SetLanguage(string value)
        {
            if (!showLanguage)
            {
                return;
            }

            showLanguage = false;
            I18n.SetCulture(new(value));
            await InsertDefaultDiaries();
            await SettingService.SetAsync(s => s.FirstSetLanguage, true);
            await SettingService.SetAsync(s => s.Language, value);
        }

        private async Task Agree()
        {
            if (!showAgreement)
            {
                return;
            }

            showAgreement = false;
            await SettingService.SetAsync(s => s.FirstAgree, true);

            NavigateController.RemoveHistoryAction(QuitApp);

            AppLifecycle.NotifyAfterFirstEntered();

            NavigationManager.NavigateTo("", replace: true);
        }

        private void Disagree()
        {
            AppLifecycle.QuitApp();
        }

        private async Task InsertDefaultDiaries()
        {
            string[] initWriteDocPaths = await StaticWebAssets.ReadRclJsonAsync<string[]>("json/init-write-doc/doc-path.json");
            var diaries = await GetDefaultDiaries(initWriteDocPaths);
            await DiaryService.AddAsync(diaries);
        }

        private async Task<List<DiaryModel>> GetDefaultDiaries(string[] paths)
        {
            var diaries = new List<DiaryModel>();
            foreach (string path in paths)
            {
                string content = await StaticWebAssets.ReadRclI18nTextAsync($"{path}/{{0}}.md", I18n.Culture);

                var diary = new DiaryModel()
                {
                    Content = content,
                };
                diaries.Add(diary);
            }
            return diaries;
        }

        private bool QuitApp()
        {
            AppLifecycle.QuitApp();
            return true;
        }
    }
}