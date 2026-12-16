using Masa.Blazor;
using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Services;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class HomeInsights : ImportantComponentBase
    {
        private const int DefaultDiaryWordCountRange = 7;
        private const int DefaultMoodDistributionRange = 30;
        private const int DefaultActiveTrendRange = 365;

        private static readonly string[] pieColors = ["#4f2be8", "#19b57a", "#f1b24f", "#d5d9e3"];

        private static readonly List<int> diaryWordCountRangeOptions = new()
        {
            7,
            15,
            30
        };

        private static readonly List<int> insightRangeOptions = new()
        {
            7,
            30,
            90,
            180,
            365
        };

        private int diaryWordCount;
        private List<int> diaryWordCountData = [];
        private double diaryWordCountGrowthRatio;

        private List<MoodInfoItem> moodDistributionInfo = new();
        private List<object> moodDistributionData = [];

        private List<int> activeTrendData = [];
        private int activeTrendDaysInRange;

        private object _diaryWordCountOptions = new();
        private object _moodDistributionOptions = new();
        private object _activeTrendOptions = new();

        [Inject]
        private MasaBlazor MasaBlazor { get; set; } = default!;

        [Inject]
        private IDiaryService DiaryService { get; set; } = default!;

        private int SelectedDiaryWordCountRange { get; set; } = DefaultDiaryWordCountRange;
        private int SelectedMoodDistributionRange { get; set; } = DefaultMoodDistributionRange;
        private int SelectedActiveTrendRange { get; set; } = DefaultActiveTrendRange;

        private string DiaryWordCountGrowthRatioColor => diaryWordCountGrowthRatio switch
        {
            > 0 => "success--text",
            < 0 => "error--text",
            _ => "d-none"
        };

        public async Task UpdateOptionsAsync()
        {
            await UpdateDiaryWordCountDataAsync();
            await UpdateMoodDistributionDataAsync();
            await UpdateActiveTrendDataAsync();

            GenOptions();

            await InvokeAsync(StateHasChanged);
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            await UpdateOptionsAsync();
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            SelectedDiaryWordCountRange = GetPersistedRangeValue(SettingService.Get(it => it.HomeInsightsDiaryWordCountRange, DefaultDiaryWordCountRange), diaryWordCountRangeOptions, DefaultDiaryWordCountRange);
            SelectedMoodDistributionRange = GetPersistedRangeValue(SettingService.Get(it => it.HomeInsightsMoodDistributionRange, DefaultMoodDistributionRange), insightRangeOptions, DefaultMoodDistributionRange);
            SelectedActiveTrendRange = GetPersistedRangeValue(SettingService.Get(it => it.HomeInsightsActiveTrendRange, DefaultActiveTrendRange), insightRangeOptions, DefaultActiveTrendRange);
        }

        protected override async Task OnResume()
        {
            await base.OnResume();

            await UpdateOptionsAsync();
        }

        private static int GetPersistedRangeValue(int value, List<int> options, int defaultValue)
        {
            if (options.Any(item => item == value))
            {
                return value;
            }

            return defaultValue;
        }

        private async Task UpdateDiaryWordCountDataAsync()
        {
            var rangeDays = SelectedDiaryWordCountRange;
            var endDate = DateTime.Today.AddDays(1);
            var startDate = endDate.AddDays(-rangeDays);

            var diaries = await DiaryService.QueryDiariesAsync(d => d.CreateTime >= startDate && d.CreateTime < endDate);

            var grouped = diaries
                .GroupBy(d => DateOnly.FromDateTime(d.CreateTime))
                .ToDictionary(g => g.Key, g => g.Sum(d => d.GetWordCount()));

            diaryWordCountData = Enumerable.Range(0, rangeDays)
                .Select(i => grouped.TryGetValue(DateOnly.FromDateTime(startDate.AddDays(i)), out var sum) ? sum : 0)
                .ToList();

            diaryWordCount = diaryWordCountData.Sum();

            var previousStart = startDate.AddDays(-rangeDays);

            var diaries2 = await DiaryService.QueryDiariesAsync(d => d.CreateTime >= previousStart && d.CreateTime < startDate);
            var previousDiaryWordCount = diaries2.Sum(d => d.GetWordCount());
            diaryWordCountGrowthRatio = previousDiaryWordCount == 0 ? 0 : (double)(diaryWordCount - previousDiaryWordCount) / previousDiaryWordCount;
        }

        private async Task UpdateMoodDistributionDataAsync()
        {
            var days = SelectedMoodDistributionRange;
            var endDate = DateTime.Today.AddDays(1);
            var startDate = endDate.AddDays(-days);

            var diaries = await DiaryService.QueryDiariesAsync(d => d.CreateTime >= startDate && d.CreateTime < endDate && !string.IsNullOrWhiteSpace(d.Mood));
            var moodCounts = diaries
                .GroupBy(d => d.Mood!)
                .Select(g => new { Mood = g.Key, Count = g.Count() })
                .ToDictionary(g => g.Mood, g => g.Count);

            var sum = moodCounts.Values.Sum();
            var topMoods = moodCounts.OrderByDescending(mc => mc.Value).Take(3).ToDictionary();
            var otherCount = sum - topMoods.Sum(mc => mc.Value);
            moodDistributionInfo = [];
            moodDistributionData = [];
            for (int i = 0; i < topMoods.Count; i++)
            {
                var mood = topMoods.ElementAt(i);
                moodDistributionInfo.Add(new MoodInfoItem(I18n.T(mood.Key), (double)mood.Value / sum, pieColors[i]));
                moodDistributionData.Add(new { Value = mood.Value, Name = I18n.T(mood.Key), ItemStyle = new { Color = pieColors[i] } });
            }

            if (otherCount > 0)
            {
                moodDistributionInfo.Add(new MoodInfoItem(I18n.T("Other"), (double)otherCount / sum, pieColors[3]));
                moodDistributionData.Add(new { Value = otherCount, Name = I18n.T("Other"), ItemStyle = new { Color = pieColors[3] } });
            }
        }

        private async Task UpdateActiveTrendDataAsync()
        {
            var days = SelectedActiveTrendRange;
            var endDate = DateTime.Today.AddDays(1);
            var startDate = endDate.AddDays(-days);

            var diaries = await DiaryService.QueryDiariesAsync(d => d.CreateTime >= startDate && d.CreateTime < endDate);
            var activeDates = diaries
                .Select(d => DateOnly.FromDateTime(d.CreateTime))
                .Distinct()
                .ToHashSet();

            activeTrendData = Enumerable.Range(0, days)
                .Select(i => activeDates.Contains(DateOnly.FromDateTime(startDate.AddDays(i))) ? 1 : 0)
                .ToList();
            activeTrendDaysInRange = activeTrendData.Sum();
        }

        private async Task UpdateDiaryWordCountRangeAsync(int value)
        {
            await UpdateDiaryWordCountDataAsync();
            GenDiaryWordCountOptions();
            StateHasChanged();
            await SettingService.SetAsync(it => it.HomeInsightsDiaryWordCountRange, value);
        }

        private async Task UpdateMoodDistributionRangeAsync(int value)
        {
            await UpdateMoodDistributionDataAsync();
            GenMoodDistributionOptions();
            StateHasChanged();
            await SettingService.SetAsync(it => it.HomeInsightsMoodDistributionRange, value);
        }

        private async Task UpdateActiveTrendRangeAsync(int value)
        {
            await UpdateActiveTrendDataAsync();
            GenActiveTrendOptions();
            StateHasChanged();
            await SettingService.SetAsync(it => it.HomeInsightsActiveTrendRange, value);
        }


        private void GenOptions()
        {
            GenDiaryWordCountOptions();
            GenMoodDistributionOptions();
            GenActiveTrendOptions();
        }

        private void GenDiaryWordCountOptions()
        {
            _diaryWordCountOptions = new
            {
                AnimationDuration = 500,
                Tooltip = new
                {
                    Trigger = "axis",
                    axisPointer = new
                    {
                        Type = "shadow"
                    }
                },
                Grid = new { Left = 3, Right = 3, Top = 3, Bottom = 3, ContainLabel = false },
                XAxis = new
                {
                    Type = "category",
                    Data = Enumerable.Repeat(string.Empty, diaryWordCountData.Count).ToArray(),
                    AxisLine = new { Show = false },
                    AxisTick = new { Show = false },
                    AxisLabel = new { Show = false }
                },
                YAxis = new
                {
                    Type = "value",
                    SplitNumber = 2,
                    AxisLine = new { Show = false },
                    AxisTick = new { Show = false },
                    AxisLabel = new { Show = false },
                    SplitLine = new
                    {
                        Show = true,
                        ShowMaxLine = false
                    }
                },
                Series = new[]
                {
                    new
                    {
                        Type = "bar",
                        Data = diaryWordCountData,
                        ItemStyle = new
                        {
                            BorderRadius = 4,
                            Color = new
                            {
                                Type = "linear",
                                X = 0, Y = 0, X2 = 0, Y2 = 1,
                                ColorStops = new object[]
                                {
                                    new { Offset = 0, Color = "#8b74ff" },
                                    new { Offset = 0.6, Color = "#5d38ee" },
                                    new { Offset = 1, Color = "#4724df" }
                                }
                            }
                        }
                    }
                }
            };
        }

        private void GenMoodDistributionOptions()
        {
            _moodDistributionOptions = new
            {
                AnimationDuration = 500,
                Tooltip = new
                {
                    Trigger = "item",
                    Position = MasaBlazor.RTL ? "left" : "right"
                },
                Series = new[]
                {
                    new
                    {
                        Type= "pie",
                        Radius= "90%",
                        Label=new
                        {
                            Show=false
                        },
                        Data = moodDistributionData
                    }
                }
            };
        }

        private void GenActiveTrendOptions()
        {
            _activeTrendOptions = new
            {
                AnimationDuration = 500,
                Tooltip = new
                {
                    Trigger = "axis"
                },
                Grid = new { Left = 3, Right = 3, Top = 3, Bottom = 3, ContainLabel = false },
                XAxis = new
                {
                    Type = "category",
                    Data = Enumerable.Repeat(string.Empty, activeTrendData.Count).ToArray(),
                    BoundaryGap = false,
                    AxisLine = new { Show = false },
                    AxisTick = new { Show = false },
                    AxisLabel = new { Show = false }
                },
                YAxis = new
                {
                    Type = "value",
                    SplitNumber = 2,
                    AxisLine = new { Show = false },
                    AxisTick = new { Show = false },
                    AxisLabel = new { Show = false },
                    SplitLine = new
                    {
                        Show = true,
                        ShowMaxLine = false,
                        LineStyle = new { Color = "#ececf2" }
                    }
                },
                Series = new[]
                {
                    new
                    {
                        Type = "line",
                        Smooth = true,
                        Symbol = "none",
                        Data = activeTrendData,
                        LineStyle = new { Color = "#4f2be8", Width = 2.5 },
                        AreaStyle = new
                        {
                            Color = new
                            {
                                Type = "linear",
                                X = 0, Y = 0, X2 = 0, Y2 = 1,
                                ColorStops = new[]
                                {
                                    new { Offset = 0, Color = "rgba(79,43,232,.28)" },
                                    new { Offset = 1, Color = "rgba(79,43,232,.05)" }
                                }
                            }
                        }
                    }
                }
            };
        }

        private record MoodInfoItem(string Name, double Ratio, string Color);
    }
}