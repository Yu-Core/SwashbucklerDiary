using System.Text.RegularExpressions;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Services;

namespace SwashbucklerDiary.Rcl.Pages;

public partial class WritingChartsPage : ImportantComponentBase
{
    private const string RememberKey = "writing-chart-remember-settings";
    private const string SettingsKey = "writing-chart-settings-v1";
    private const string LegacyBlacklistKey = "writing-chart-excluded-ids";
    [Inject] private IDiaryService DiaryService { get; set; } = default!;
    [Inject] private IAppFileSystem AppFileSystem { get; set; } = default!;

    private List<WritingChartBuilder.Entry> diaries = [];
    private List<ImageResult> images = [];
    private bool busy;
    private string? error;
    private string? startText, endText, monthlyYearText, heatmapYearText, searchText;
    // Starting values from the user's existing chart script; subsequent edits live in localStorage.
    private static readonly string DefaultExcludedText = "";
    private string excludedText = DefaultExcludedText;
    private bool daily = true, monthly = true, yearlyLine = true, monthlyLine = true,
        heatmap = true, longest = true, streak = true;
    private int dailyTop = 3, monthlyTop = 3, longestTop = 3, streakTop = 3;
    private int overviewFontPercent = 130;
    private bool rememberSettings;

    private IEnumerable<WritingChartBuilder.Entry> MatchingDiaries =>
        diaries.Where(d => string.IsNullOrWhiteSpace(searchText) ||
            d.Id.ToString().Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase) ||
            d.Title.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(d => d.Day).Take(100);

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        try
        {
            diaries = WritingChartBuilder.Read(await DiaryService.QueryDiariesAsync());
        }
        catch (Exception ex) { error = ex.Message; }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (!firstRender) return;
        try
        {
            rememberSettings = await JS.InvokeAsync<string?>("localStorage.getItem", RememberKey) == "true";
            if (rememberSettings)
            {
                var saved = await JS.InvokeAsync<string?>("localStorage.getItem", SettingsKey);
                if (saved is not null && JsonSerializer.Deserialize<SavedSettings>(saved) is { } settings)
                    ApplySettings(settings);
            }
            await InvokeAsync(StateHasChanged);
        }
        catch (Exception ex) when (ex is JSException or JsonException)
        {
            error = "已保存的设置无法读取，请重置选项后重试。";
            await InvokeAsync(StateHasChanged);
        }
    }

    private Task StartChanged(ChangeEventArgs e)
    {
        startText = e.Value?.ToString();
        return SettingsChanged();
    }

    private Task EndChanged(ChangeEventArgs e)
    {
        endText = e.Value?.ToString();
        return SettingsChanged();
    }

    private async Task RememberChanged()
    {
        try
        {
            await JS.InvokeVoidAsync("localStorage.setItem", RememberKey, rememberSettings ? "true" : "false");
            if (rememberSettings) await SettingsChanged();
            else await JS.InvokeVoidAsync("localStorage.removeItem", SettingsKey);
        }
        catch (JSException ex) { error = $"保存设置失败：{ex.Message}"; }
    }

    private async Task SettingsChanged()
    {
        if (!rememberSettings) return;
        try
        {
            await JS.InvokeVoidAsync("localStorage.setItem", SettingsKey,
                JsonSerializer.Serialize(CaptureSettings()));
        }
        catch (JSException ex) { error = $"保存设置失败：{ex.Message}"; }
    }

    private async Task ResetSettings()
    {
        if (busy) return;
        ApplySettings(new SavedSettings { ExcludedText = DefaultExcludedText });
        rememberSettings = false;
        searchText = null;
        images.Clear();
        error = null;
        try
        {
            await JS.InvokeVoidAsync("localStorage.removeItem", RememberKey);
            await JS.InvokeVoidAsync("localStorage.removeItem", SettingsKey);
            await JS.InvokeVoidAsync("localStorage.removeItem", LegacyBlacklistKey);
        }
        catch (JSException ex) { error = $"清除已保存设置失败：{ex.Message}"; }
    }

    private SavedSettings CaptureSettings() => new()
    {
        StartText = startText,
        EndText = endText,
        MonthlyYearText = monthlyYearText,
        HeatmapYearText = heatmapYearText,
        ExcludedText = excludedText,
        Daily = daily,
        Monthly = monthly,
        YearlyLine = yearlyLine,
        MonthlyLine = monthlyLine,
        Heatmap = heatmap,
        Longest = longest,
        Streak = streak,
        DailyTop = dailyTop,
        MonthlyTop = monthlyTop,
        LongestTop = longestTop,
        StreakTop = streakTop,
        OverviewFontPercent = overviewFontPercent
    };

    private void ApplySettings(SavedSettings settings)
    {
        startText = settings.StartText;
        endText = settings.EndText;
        monthlyYearText = settings.MonthlyYearText;
        heatmapYearText = settings.HeatmapYearText;
        excludedText = settings.ExcludedText ?? DefaultExcludedText;
        daily = settings.Daily; monthly = settings.Monthly;
        yearlyLine = settings.YearlyLine; monthlyLine = settings.MonthlyLine;
        heatmap = settings.Heatmap; longest = settings.Longest; streak = settings.Streak;
        dailyTop = settings.DailyTop; monthlyTop = settings.MonthlyTop;
        longestTop = settings.LongestTop; streakTop = settings.StreakTop;
        overviewFontPercent = settings.OverviewFontPercent;
    }

    internal sealed class SavedSettings
    {
        public SavedSettings() { }
        public string? StartText { get; set; }
        public string? EndText { get; set; }
        public string? MonthlyYearText { get; set; }
        public string? HeatmapYearText { get; set; }
        public string? ExcludedText { get; set; }
        public bool Daily { get; set; } = true;
        public bool Monthly { get; set; } = true;
        public bool YearlyLine { get; set; } = true;
        public bool MonthlyLine { get; set; } = true;
        public bool Heatmap { get; set; } = true;
        public bool Longest { get; set; } = true;
        public bool Streak { get; set; } = true;
        public int DailyTop { get; set; } = 3;
        public int MonthlyTop { get; set; } = 3;
        public int LongestTop { get; set; } = 3;
        public int StreakTop { get; set; } = 3;
        public int OverviewFontPercent { get; set; } = 130;
    }

    private async Task Generate()
    {
        if (busy) return;
        busy = true;
        error = null;
        images.Clear();
        await InvokeAsync(StateHasChanged);
        // Give Blazor a chance to paint the blocking overlay before expensive work.
        await Task.Delay(50);
        IJSObjectReference? module = null;
        try
        {
            if (overviewFontPercent is < 100 or > 160)
                throw new ArgumentException("综合图统计文字字号须在 100% 到 160% 之间。");
            diaries = WritingChartBuilder.Read(await DiaryService.QueryDiariesAsync());
            var options = new WritingChartBuilder.Options
            {
                Start = ParseDate(startText),
                End = ParseDate(endText),
                MonthlyYear = ParseYear(monthlyYearText),
                HeatmapYear = ParseYear(heatmapYearText),
                DailyTop = dailyTop,
                MonthlyTop = monthlyTop,
                LongestTop = longestTop,
                StreakTop = streakTop,
                Daily = daily,
                Monthly = monthly,
                YearlyLine = yearlyLine,
                MonthlyLine = monthlyLine,
                Heatmap = heatmap,
                Longest = longest,
                Streak = streak,
                Excluded = ParseIds(excludedText)
            };
            var charts = WritingChartBuilder.Build(diaries, options);
            if (charts.Count == 0) throw new ArgumentException("请至少开启一张图。");
            await SettingsChanged();
            var overviewCharts = WritingChartBuilder.Build(diaries, options, overviewFontPercent / 100d);
            charts.Insert(0, WritingChartBuilder.Overview(overviewCharts));
            module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/SwashbucklerDiary.Rcl/js/writingCharts.js");
            foreach (var chart in charts)
            {
                // Canvas converts SVG to real PNG; keep temp file for manual save.
                await using var reference = await module.InvokeAsync<IJSStreamReference>("renderPng", chart.Svg);
                await using var stream = await reference.OpenReadStreamAsync(100_000_000);
                string name = $"{chart.Key}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                string path = await AppFileSystem.CreateTempFileAsync(name, stream);
                images.Add(new ImageResult(chart.Title, chart.DataUrl, path, name));
            }
        }
        catch (Exception ex)
        {
            images.Clear();
            error = $"生成失败：{ex.Message}";
        }
        finally
        {
            if (module is not null) await module.DisposeAsync();
            busy = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private async Task Save(ImageResult image)
    {
        if (busy) return;
        try
        {
            if (!await PlatformIntegration.TryStorageWritePermission()) return;
            if (await PlatformIntegration.SaveFileAsync(image.FileName, image.FilePath))
                await AlertService.SuccessAsync("图片已保存");
        }
        catch (Exception ex) { error = $"保存失败：{ex.Message}"; }
    }

    private static DateOnly? ParseDate(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : DateOnly.ParseExact(value, "yyyy-MM-dd");
    private static int ParseYear(string? value) =>
        string.IsNullOrWhiteSpace(value) ? 0 : int.Parse(value);
    private static HashSet<Guid> ParseIds(string value)
    {
        var ids = new HashSet<Guid>();
        foreach (string token in Regex.Split(value.Trim(), @"[\s,，;；]+"))
        {
            if (token.Length == 0) continue;
            if (!Guid.TryParse(token, out var id))
                throw new ArgumentException($"黑名单 Id 格式错误：{token}");
            ids.Add(id);
        }
        return ids;
    }

    private sealed record ImageResult(string Title, string PreviewUrl, string FilePath, string FileName);
}
