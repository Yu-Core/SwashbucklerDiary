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
    private const string ActiveBlacklistKey = "writing-chart-active-blacklist-v1";
    private const string PresetSlotsKey = "writing-chart-blacklist-presets-v2";
    private const string LegacyPresetSlotsKey = "writing-chart-blacklist-presets-v1";
    private const string RecoveredSlotOneKey = "writing-chart-blacklist-recovered-slot-one";
    private readonly Dictionary<int, string> blacklistSlots = new() { [1] = DefaultExcludedText };
    private int selectedSlot = 1;
    private string? recoveredSlotOne;
    private const string LegacyBlacklistKey = "writing-chart-excluded-ids";
    [Inject] private IDiaryService DiaryService { get; set; } = default!;
    [Inject] private IAppFileSystem AppFileSystem { get; set; } = default!;

    private List<WritingChartBuilder.Entry> diaries = [];
    private List<ImageResult> images = [];
    private bool busy;
    private string? error;
    private string? startText, endText, monthlyYearText, heatmapYearText, searchText;
    private static readonly string DefaultExcludedText = "";

    // Import only when explicitly requested. Preserve the current list.
    private async Task ImportPresetBlacklist()
    {
        try
        {
            var existing = ParseIds(excludedText);
            if (!blacklistSlots.TryGetValue(selectedSlot, out var content))
            {
                error = "此预设槽位尚未保存。";
                return;
            }
            var preset = ParseIds(content);
            excludedText = string.Join("\n", existing.Concat(preset).Distinct().Select(id => id.ToString()));
            await BlacklistChanged();
        }
        catch (ArgumentException ex) { error = ex.Message; }
    }

    private async Task BlacklistChanged()
    {
        try
        {
            await JS.InvokeVoidAsync("localStorage.setItem", ActiveBlacklistKey, excludedText);
            await SettingsChanged();
        }
        catch (JSException ex) { error = $"保存黑名单失败：{ex.Message}"; }
    }

    private async Task ClearBlacklist()
    {
        if (busy || !await JS.InvokeAsync<bool>("confirm", "确定清空当前黑名单吗？已保存的预设不会删除。")) return;
        excludedText = "";
        await BlacklistChanged();
    }

    private async Task WriteDiaryToBlacklist(Guid id)
    {
        try
        {
            var ids = ParseIds(excludedText);
            ids.Add(id);
            excludedText = string.Join("\n", ids.Select(x => x.ToString()));
            await BlacklistChanged();
        }
        catch (ArgumentException ex) { error = ex.Message; }
    }

    private async Task CopyDiaryId(Guid id)
    {
        try { await JS.InvokeVoidAsync("navigator.clipboard.writeText", id.ToString()); }
        catch (JSException ex) { error = $"复制失败，请手动复制 Id：{ex.Message}"; }
    }

    private async Task SaveBlacklistSlot()
    {
        if (selectedSlot is < 1 or > 10) return;
        try
        {
            ParseIds(excludedText);
            if (blacklistSlots.ContainsKey(selectedSlot) &&
                !await JS.InvokeAsync<bool>("confirm", $"确定覆盖 {selectedSlot} 号预设吗？")) return;
            blacklistSlots[selectedSlot] = excludedText;
            await JS.InvokeVoidAsync("localStorage.setItem", PresetSlotsKey, JsonSerializer.Serialize(blacklistSlots));
        }
        catch (Exception ex) when (ex is ArgumentException or JSException) { error = ex.Message; }
    }

    private async Task LoadBlacklistSlot()
    {
        if (!blacklistSlots.TryGetValue(selectedSlot, out var content))
        {
            error = "此预设槽位尚未保存。";
            return;
        }
        await LoadBlacklistText(content);
    }

    private async Task LoadBlacklistText(string content)
    {
        if (!string.IsNullOrWhiteSpace(excludedText) &&
            !await JS.InvokeAsync<bool>("confirm", "载入预设将替换当前黑名单，确定继续吗？")) return;
        excludedText = content;
        await BlacklistChanged();
    }

    private async Task LoadRecoveredSlotOne()
    {
        if (recoveredSlotOne is not null)
            await LoadBlacklistText(recoveredSlotOne);
    }

    private async Task InitializeBlacklistSlots()
    {
        recoveredSlotOne = await JS.InvokeAsync<string?>("localStorage.getItem", RecoveredSlotOneKey);
        var saved = await JS.InvokeAsync<string?>("localStorage.getItem", PresetSlotsKey);
        if (saved is not null)
        {
            // A previously migrated slot 1 may be empty or edited. Keep it as saved.
            ReadBlacklistSlots(saved);
            return;
        }

        var legacy = await JS.InvokeAsync<string?>("localStorage.getItem", LegacyPresetSlotsKey);
        if (legacy is not null) ReadBlacklistSlots(legacy);
        if (blacklistSlots.TryGetValue(1, out var oldSlotOne) &&
            !string.Equals(oldSlotOne, DefaultExcludedText, StringComparison.Ordinal))
        {
            int freeSlot = Enumerable.Range(2, 9).FirstOrDefault(slot => !blacklistSlots.ContainsKey(slot));
            if (freeSlot != 0)
            {
                blacklistSlots[freeSlot] = oldSlotOne;
                blacklistNotice = $"原 1 号预设已移至 {freeSlot} 号。";
            }
            else
            {
                // All ten slots were occupied. Retain the previous slot 1 for recovery.
                recoveredSlotOne = oldSlotOne;
                await JS.InvokeVoidAsync("localStorage.setItem", RecoveredSlotOneKey, oldSlotOne);
                blacklistNotice = "原 1 号预设已另行保留，可通过下方按钮恢复到当前名单。";
            }
        }
        blacklistSlots[1] = DefaultExcludedText;
        await JS.InvokeVoidAsync("localStorage.setItem", PresetSlotsKey, JsonSerializer.Serialize(blacklistSlots));
    }

    private string? blacklistNotice;

    private void ReadBlacklistSlots(string json)
    {
        var savedSlots = JsonSerializer.Deserialize<Dictionary<int, string>>(json);
        blacklistSlots.Clear();
        if (savedSlots is null) return;
        foreach (var (slot, content) in savedSlots)
            if (slot is >= 1 and <= 10 && content is not null)
                blacklistSlots[slot] = content;
    }

    private string excludedText = "";
    private bool daily = true, monthly = true, yearlyLine = true, monthlyLine = true,
        heatmap = true, longest = true, streak = true;
    private int dailyTop = 3, monthlyTop = 3, longestTop = 3, streakTop = 3;
    private int overviewTitlePercent = 300;
    private readonly Dictionary<string, ChartFontSettings> chartFonts = new()
    {
        ["daily"] = new(),
        ["monthly"] = new(),
        ["yearly"] = new(),
        ["monthlyLine"] = new(),
        ["heatmap"] = new(),
        ["longest"] = new(),
        ["streak"] = new()
    };
    private readonly Dictionary<string, OverviewChartFontSettings> overviewFonts = new()
    {
        ["daily"] = new(),
        ["monthly"] = new(),
        ["yearly"] = new(),
        ["monthlyLine"] = new(),
        ["heatmap"] = new()
        {
            TitlePercent = 100,
            LabelPercent = 125
        },
        ["longest"] = new(),
        ["streak"] = new()
    };
    private static readonly (string Key, string Name)[] FontOptions =
    [
        ("daily", "单日总字数榜"), ("monthly", "单月总字数榜"),
        ("yearly", "年度总字数折线图"), ("monthlyLine", "月度总字数折线图"),
        ("heatmap", "逐日字数热力图"), ("longest", "单篇最长日记榜"),
        ("streak", "连续写作天数榜")
    ];
    private bool rememberSettings;

    private IEnumerable<WritingChartBuilder.Entry> MatchingDiaries =>
        diaries.Where(d => string.IsNullOrWhiteSpace(searchText) ||
            d.Id.ToString().Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase) ||
            d.Title.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase) ||
            d.Content.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(d => d.Day).Take(100);

    private string DiaryPreview(WritingChartBuilder.Entry diary)
    {
        const int previewLength = 100;
        string content = Regex.Replace(diary.Content, @"\s+", " ").Trim();
        if (content.Length == 0) return "（无正文）";
        if (content.Length <= previewLength) return content;

        // Show text near a matching body keyword, otherwise show the opening text.
        int match = string.IsNullOrWhiteSpace(searchText) ? -1 :
            content.IndexOf(searchText.Trim(), StringComparison.OrdinalIgnoreCase);
        int start = match < 0 ? 0 : Math.Clamp(match - 24, 0, content.Length - previewLength);
        if (start > 0 && char.IsLowSurrogate(content[start])) start--;
        int end = Math.Min(content.Length, start + previewLength);
        if (end < content.Length && char.IsHighSurrogate(content[end - 1])) end--;
        return (start > 0 ? "…" : "") + content[start..end] + (end < content.Length ? "…" : "");
    }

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
            var active = await JS.InvokeAsync<string?>("localStorage.getItem", ActiveBlacklistKey);
            if (active is not null) excludedText = active;
            await InitializeBlacklistSlots();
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
        string currentBlacklist = excludedText;
        ApplySettings(new SavedSettings { ExcludedText = currentBlacklist });
        rememberSettings = false;
        searchText = null;
        images.Clear();
        error = null;
        try
        {
            await JS.InvokeVoidAsync("localStorage.removeItem", RememberKey);
            await JS.InvokeVoidAsync("localStorage.removeItem", SettingsKey);
            await JS.InvokeVoidAsync("localStorage.removeItem", LegacyBlacklistKey);
            await JS.InvokeVoidAsync("localStorage.setItem", ActiveBlacklistKey, currentBlacklist);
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
        OverviewTitlePercent = overviewTitlePercent,
        OverviewFonts = overviewFonts.ToDictionary(x => x.Key,
            x => new OverviewChartFontSettings
            {
                TitlePercent = x.Value.TitlePercent,
                LabelPercent = x.Value.LabelPercent,
                UseSingle = x.Value.UseSingle
            }),
        ChartFonts = chartFonts.ToDictionary(x => x.Key,
            x => new ChartFontSettings
            {
                TitlePercent = x.Value.TitlePercent,
                LabelPercent = x.Value.LabelPercent
            })
    };

    private void ApplySettings(SavedSettings settings)
    {
        startText = settings.StartText;
        endText = settings.EndText;
        monthlyYearText = settings.MonthlyYearText;
        heatmapYearText = settings.HeatmapYearText;
        excludedText = settings.ExcludedText ?? "";
        daily = settings.Daily; monthly = settings.Monthly;
        yearlyLine = settings.YearlyLine; monthlyLine = settings.MonthlyLine;
        heatmap = settings.Heatmap; longest = settings.Longest; streak = settings.Streak;
        dailyTop = settings.DailyTop; monthlyTop = settings.MonthlyTop;
        longestTop = settings.LongestTop; streakTop = settings.StreakTop;
        overviewTitlePercent = settings.OverviewTitlePercent;
        foreach (var (key, value) in chartFonts)
        {
            var stored = settings.ChartFonts is not null &&
                settings.ChartFonts.TryGetValue(key, out var found) ? found : null;
            value.TitlePercent = stored?.TitlePercent ?? 100;
            value.LabelPercent = stored?.LabelPercent ?? 100;
        }
        foreach (var (key, value) in overviewFonts)
        {
            if (settings.OverviewFonts is not null &&
                settings.OverviewFonts.TryGetValue(key, out var stored) && stored is not null)
            {
                value.TitlePercent = stored.TitlePercent;
                value.LabelPercent = stored.LabelPercent;
                value.UseSingle = stored.UseSingle;
            }
            else
            {
                value.TitlePercent = key == "heatmap" ? 100 : 200;
                value.LabelPercent = key == "heatmap" ? 125 : 200;
                value.UseSingle = false;
            }
        }
    }

    internal sealed class ChartFontSettings
    {
        public int TitlePercent { get; set; } = 100;
        public int LabelPercent { get; set; } = 100;
    }

    internal sealed class OverviewChartFontSettings
    {
        public int TitlePercent { get; set; } = 200;
        public int LabelPercent { get; set; } = 200;
        public bool UseSingle { get; set; }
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
        public int OverviewTitlePercent { get; set; } = 300;
        public Dictionary<string, ChartFontSettings>? ChartFonts { get; set; }
        public Dictionary<string, OverviewChartFontSettings>? OverviewFonts { get; set; }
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
            if (overviewTitlePercent is < 100 or > 300 || chartFonts.Values.Any(f =>
                f.TitlePercent is < 100 or > 300 || f.LabelPercent is < 100 or > 300) ||
                overviewFonts.Values.Any(f => !f.UseSingle &&
                    (f.TitlePercent is < 100 or > 300 || f.LabelPercent is < 100 or > 300)))
                throw new ArgumentException("图表标题和标签字号须在 100% 到 300% 之间。");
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
            var fonts = chartFonts.ToDictionary(x => x.Key, x =>
                new WritingChartBuilder.FontScale(x.Value.TitlePercent / 100d,
                    x.Value.LabelPercent / 100d));
            var charts = WritingChartBuilder.Build(diaries, options, fonts);
            if (charts.Count == 0) throw new ArgumentException("请至少开启一张图。");
            await SettingsChanged();
            var overviewChartFonts = overviewFonts.ToDictionary(x => x.Key, x =>
                x.Value.UseSingle ? fonts[x.Key] :
                new WritingChartBuilder.FontScale(x.Value.TitlePercent / 100d,
                    x.Value.LabelPercent / 100d));
            var overviewCharts = WritingChartBuilder.Build(diaries, options, overviewChartFonts);
            charts.Insert(0, WritingChartBuilder.Overview(overviewCharts,
                overviewTitlePercent / 100d));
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

    private static DateOnly? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (DateOnly.TryParseExact(value.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out var date)) return date;
        throw new ArgumentException("日期请使用 yyyy-MM-dd 格式，例如 2026-12-20。");
    }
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
