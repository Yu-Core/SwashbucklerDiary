using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class LocationPage : ImportantComponentBase
    {
        bool showAdd;

        List<LocationModel> locations = [];

        private Dictionary<string, string> statisticalData = new();

        [Inject]
        ILocationService LocationService { get; set; } = default!;

        [Inject]
        IDiaryService DiaryService { get; set; } = default!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                await UpdateLocationsAsync();
                StateHasChanged();
            }
        }

        async Task UpdateLocationsAsync()
        {
            locations = await LocationService.QueryAsync();
            await UpdateStatisticalDataAsync();
        }

        private async Task UpdateStatisticalDataAsync()
        {
            var locationNames = locations
                .Select(it => it.Name)
                .Distinct()
                .ToList();
            var diaries = await DiaryService.QueryDiariesAsync(it => locationNames.Contains(it.Location));
            var usedLocationCount = diaries
                .Select(it => it.Location)
                .Distinct()
                .Count();
            var topLocation = diaries
                .GroupBy(it => it.Location)
                .OrderByDescending(it => it.Count())
                .FirstOrDefault();

            statisticalData = new Dictionary<string, string>
            {
                ["Location count"] = locations.Count.ToString(),
                ["Used locations"] = usedLocationCount.ToString(),
                ["Unused locations"] = (locations.Count - usedLocationCount).ToString(),
                ["Most used location"] = topLocation?.Key ?? "-",
            };
        }
    }
}
