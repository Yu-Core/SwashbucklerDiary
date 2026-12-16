using Masa.Blazor;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class SponsorPage : ImportantComponentBase
    {
        private StringNumber tab = 0;

        private string? src;

        private string? whyDevelopDescription;

        private bool showPreviewImage;

        private List<EntryListItem> sponsorTypeListItems = [];

        private List<string> sponsors = [];

        private readonly List<TabListItem> tabListItems =
        [
            new("volunteer_activism","Sponsor us","sponsor"),
            new("list_alt","Sponsor list","sponsorList"),
        ];

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            await InitDataAsync();
        }

        protected override async Task InitializeDefaultsAsync()
        {
            await base.InitializeDefaultsAsync();

            var sponsorTypes = await StaticWebAssets.ReadRclJsonAsync<List<CodeSource>>("json/sponsor/sponsor-type.json");
            sponsorTypeListItems = sponsorTypes.Select(it => new EntryListItem(this, it.Icon ?? string.Empty, it.Name ?? string.Empty, () => OpenSponsorDialog(it.Url))).ToList();
            sponsors = await StaticWebAssets.ReadRclJsonAsync<List<string>>("json/sponsor/sponsor-list.json");
            Random random = new();
            sponsors = sponsors.OrderBy(x => random.Next()).ToList();
        }

        private void OpenSponsorDialog(string? src)
        {
            this.src = src;
            showPreviewImage = true;
        }

        private async Task InitDataAsync()
        {
            whyDevelopDescription = await StaticWebAssets.ReadRclI18nTextAsync("docs/why-develop/{0}.md", I18n.Culture);
        }
    }
}
