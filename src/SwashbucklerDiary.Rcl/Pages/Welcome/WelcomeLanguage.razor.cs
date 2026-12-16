using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using System.Globalization;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class WelcomeLanguage
    {
        private bool loading;

        private bool disabled;

        private string? selectedLanguage;

        private List<EntryListItem<CultureInfo>> languageListItems = [];

        [Inject]
        private II18nService I18n { get; set; } = default!;

        [Parameter]
        public bool Show { get; set; }

        [Parameter]
        public EventCallback<string> OnClick { get; set; }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            SetLanguageListItems();
        }

        private void SetLanguageListItems()
        {
            languageListItems = I18n.SupportedCultures.OrderByDescending(it => it.Name)
                .Select(culture => new EntryListItem<CultureInfo>(this, icon: string.Empty, title: string.Empty, _ => HandleOnOK(culture.Name), culture)).ToList();
        }

        private async Task HandleOnOK(string language)
        {
            loading = true;
            disabled = true;
            selectedLanguage = language;

            if (OnClick.HasDelegate)
            {
                await OnClick.InvokeAsync(language);
            }

            loading = false;
            disabled = false;
            selectedLanguage = null;
        }
    }
}
