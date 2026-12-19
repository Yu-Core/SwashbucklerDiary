using System.Globalization;
using System.Security;
using System.Text;
using System.Xml;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages;

// Self-contained SVG charts. Uses the same word count as the Mine statistics card.
internal static class WritingChartBuilder
{
    internal sealed record Entry(Guid Id, DateOnly Day, string Title, int Words);
    internal sealed record Chart(string Key, string Title, string Svg, int Width, int Height)
    {
        internal string DataUrl => "data:image/svg+xml;base64," +
            Convert.ToBase64String(Encoding.UTF8.GetBytes(Svg));
        internal List<(string Label, long Value)>? BarRows { get; init; }
        internal string BarColor { get; init; } = "";
        internal bool LongTitles { get; init; }
        internal string BarUnit { get; init; } = "字";
        internal double TextScale { get; init; } = 1;
    }
    internal sealed class Options
    {
        public DateOnly? Start { get; set; }
        public DateOnly? End { get; set; }
        public int MonthlyYear { get; set; }
        public int HeatmapYear { get; set; }
        public int DailyTop { get; set; } = 3;
        public int MonthlyTop { get; set; } = 3;
        public int LongestTop { get; set; } = 3;
        public int StreakTop { get; set; } = 3;
        public bool Daily { get; set; } = true;
        public bool Monthly { get; set; } = true;
        public bool YearlyLine { get; set; } = true;
        public bool MonthlyLine { get; set; } = true;
        public bool Heatmap { get; set; } = true;
        public bool Longest { get; set; } = true;
        public bool Streak { get; set; } = true;
        public HashSet<Guid> Excluded { get; set; } = [];
    }

    internal static List<Entry> Read(IEnumerable<DiaryModel> diaries) => diaries
        .Where(d => !d.Template)
        .Select(d => new Entry(d.Id, DateOnly.FromDateTime(d.CreateTime),
            d.Title ?? "无标题", d.GetWordCount())).ToList();

    internal static List<Chart> Build(List<Entry> source, Options options, double textScale = 1)
    {
        if (options.Start is not null && options.End is not null && options.Start > options.End)
            throw new ArgumentException("开始日期不能晚于结束日期。");
        if (new[] { options.DailyTop, options.MonthlyTop, options.LongestTop, options.StreakTop }
            .Any(n => n is < 1 or > 50))
            throw new ArgumentException("榜单数量必须在 1 到 50 之间。");
        var full = source.Where(d => (options.Start is null || d.Day >= options.Start)
            && (options.End is null || d.Day <= options.End)).ToList();
        if (full.Count == 0) throw new ArgumentException("日期范围内没有日记。");
        var filtered = full.Where(d => !options.Excluded.Contains(d.Id)).ToList();
        var latest = full.Max(d => d.Day);
        int monthlyYear = options.MonthlyYear == 0 ? latest.Year : options.MonthlyYear;
        int heatmapYear = options.HeatmapYear == 0 ? latest.Year : options.HeatmapYear;
        if (monthlyYear is < 1 or > 9999 || heatmapYear is < 1 or > 9999)
            throw new ArgumentException("年份须在 1 到 9999 之间。");

        var charts = new List<Chart>();
        if (options.Daily)
            charts.Add(Bars("daily", $"单日总字数 Top {options.DailyTop}",
                filtered.GroupBy(d => d.Day).Select(g => (g.Key.ToString("yyyy-MM-dd"),
                    (long)g.Sum(d => d.Words), g.Key))
                    .OrderByDescending(x => x.Item2).ThenBy(x => x.Key)
                    .Take(options.DailyTop).Select(x => (x.Item1, x.Item2)).ToList(), "#4b86c5", textScale: textScale));
        if (options.Monthly)
            charts.Add(Bars("monthly", $"单月总字数 Top {options.MonthlyTop}",
                filtered.GroupBy(d => (d.Day.Year, d.Day.Month))
                    .Select(g => (g.Key, Words: (long)g.Sum(d => d.Words)))
                    .OrderByDescending(x => x.Words).ThenBy(x => x.Key)
                    .Take(options.MonthlyTop)
                    .Select(x => ($"{x.Key.Year}年{x.Key.Month:00}月", x.Words)).ToList(), "#51a49a", textScale: textScale));
        // Deliberately include excluded diaries in the two trend lines only.
        if (options.YearlyLine)
        {
            var totals = full.GroupBy(d => d.Day.Year)
                .ToDictionary(g => g.Key, g => (long)g.Sum(d => d.Words));
            charts.Add(Line("yearly", "年度总字数", Enumerable.Range(totals.Keys.Min(),
                totals.Keys.Max() - totals.Keys.Min() + 1)
                .Select(y => (y.ToString(), (long?)totals.GetValueOrDefault(y))).ToList(), "#4475bd", textScale));
        }
        if (options.MonthlyLine)
        {
            var totals = full.Where(d => d.Day.Year == monthlyYear)
                .GroupBy(d => d.Day.Month)
                .ToDictionary(g => g.Key, g => (long)g.Sum(d => d.Words));
            charts.Add(Line("monthlyLine", $"{monthlyYear}年月度总字数",
                Enumerable.Range(1, 12).Select(month =>
                {
                    var first = new DateOnly(monthlyYear, month, 1);
                    var last = new DateOnly(monthlyYear, month, DateTime.DaysInMonth(monthlyYear, month));
                    // Months wholly outside selected range are absent, not zero.
                    long? words = (options.Start is not null && last < options.Start)
                        || (options.End is not null && first > options.End)
                        || first > latest ? null : totals.GetValueOrDefault(month);
                    return ($"{month}月", words);
                }).ToList(), "#c9854d", textScale));
        }
        if (options.Heatmap) charts.Add(Heatmap(filtered, heatmapYear, options, latest, textScale));
        if (options.Longest)
            charts.Add(Bars("longest", $"单篇最长日记 Top {options.LongestTop}",
                filtered.OrderByDescending(d => d.Words).ThenBy(d => d.Day).ThenBy(d => d.Id)
                    .Take(options.LongestTop).Select(d =>
                        ($"{d.Day:yyyy-MM-dd}  {d.Title}", (long)d.Words)).ToList(), "#a384be", true, textScale: textScale));
        if (options.Streak)
            charts.Add(Bars("streak", $"连续写作天数 Top {options.StreakTop}",
                Streaks(filtered).Take(options.StreakTop)
                    .Select(s => ($"{s.Start:yyyy-MM-dd} 至 {s.End:yyyy-MM-dd}", (long)s.Days))
                    .ToList(), "#d28a7a", false, "天", textScale));
        return charts;
    }

    private static IEnumerable<(DateOnly Start, DateOnly End, int Days)> Streaks(List<Entry> entries)
    {
        var days = entries.Select(d => d.Day).Distinct().OrderBy(d => d).ToList();
        var result = new List<(DateOnly Start, DateOnly End, int Days)>();
        if (days.Count == 0) return result;
        var start = days[0]; var end = start;
        foreach (var day in days.Skip(1))
        {
            if (end < DateOnly.MaxValue && day == end.AddDays(1)) { end = day; continue; }
            result.Add((start, end, end.DayNumber - start.DayNumber + 1));
            start = end = day;
        }
        result.Add((start, end, end.DayNumber - start.DayNumber + 1));
        return result.OrderByDescending(s => s.Days).ThenBy(s => s.Start);
    }

    private static Chart Bars(string key, string title, List<(string Label, long Value)> rows,
        string color, bool longTitles = false, string unit = "字", double textScale = 1,
        int? targetHeight = null)
    {
        const int width = 1200;
        const int titleLineLength = 32;
        // A shared bar origin keeps bars comparable. Right-align every label
        // immediately beside that origin, regardless of its own length.
        int labelWidth = rows.Select(row => longTitles
            ? Math.Max(EstimateWidth(row.Label.Length >= 12 ? row.Label[..12] : row.Label, 16, textScale),
                Chunks(row.Label.Length >= 12 ? row.Label[12..] : row.Label, titleLineLength)
                    .Max(chunk => EstimateWidth(chunk, 13, textScale)))
            : EstimateWidth(row.Label, 18, textScale)).DefaultIfEmpty(120).Max();
        int barX = Math.Clamp(labelWidth + 45, 180, longTitles ? 800 : 600);
        // Allocate enough vertical space for every character of a long title.
        int[] rowHeights = rows.Select(r => longTitles
            ? (int)Math.Ceiling((76 + 24 * Chunks(r.Label.Length >= 12 ? r.Label[12..] : r.Label,
                titleLineLength).Count()) * textScale)
            : (int)Math.Ceiling(54 * textScale)).ToArray();
        int naturalHeight = Math.Max(260, 140 + rowHeights.Sum());
        int height = Math.Max(naturalHeight, targetHeight ?? naturalHeight);
        // Only a paired chart in the overview supplies targetHeight. Its extra
        // height goes into the actual bars, not an empty area below the plot.
        int extra = targetHeight is not null && rows.Count > 0
            ? Math.Max(0, height - (140 + rowHeights.Sum())) : 0;
        int extraPerRow = rows.Count > 0 ? extra / rows.Count : 0;
        int remainder = rows.Count > 0 ? extra % rows.Count : 0;
        var b = Begin(width, height, title);
        if (rows.Count == 0) b.Append(Text(600, 160, "当前范围内无数据", 20, "#697586", "middle", textScale));
        long max = Math.Max(1, rows.Select(x => x.Value).DefaultIfEmpty().Max());
        int y = 110;
        for (int i = 0; i < rows.Count; i++)
        {
            var label = rows[i].Label;
            if (longTitles)
            {
                string datePart = label.Length >= 12 ? label[..12] : "";
                string rest = label.Length >= 12 ? label[12..] : label;
                var chunks = Chunks(rest, titleLineLength).ToList();
                b.Append(Text(barX - 18, y + 13 * textScale, datePart, 16, "#40516a", "end", textScale));
                for (int j = 0; j < chunks.Count; j++)
                    b.Append(Text(barX - 18, y + (41 + j * 24) * textScale, chunks[j],
                        chunks.Count > 3 ? 11 : 13, "#40516a", "end", textScale));
                b.Append($"<title>{Escape(label)}</title>");
            }
            else b.Append(Text(barX - 18, y + 39 * textScale, label, 18, "#40516a", "end", textScale));
            int length = (int)Math.Round((1080d - barX) * rows[i].Value / max);
            double barY = y + (longTitles ? 52 + 24 * Chunks(label.Length >= 12 ? label[12..] : label,
                titleLineLength).Count() : 29) * textScale;
            int addedHeight = extraPerRow + (i < remainder ? 1 : 0);
            int thickness = 14 + addedHeight;
            b.Append($"<rect x='{barX}' y='{barY.ToString("F1", CultureInfo.InvariantCulture)}' width='{Math.Max(2, length)}' height='{thickness}' rx='7' fill='{color}'/>");
            b.Append(Text(barX, barY - 6 * textScale, $"{rows[i].Value:N0} {unit}", 15, "#40516a", "start", textScale));
            y += rowHeights[i] + addedHeight;
        }
        return End(key, title, b, width, height) with
        {
            BarRows = rows, BarColor = color, LongTitles = longTitles,
            BarUnit = unit, TextScale = textScale
        };
    }

    private static int EstimateWidth(string s, int size, double scale = 1) =>
        (int)Math.Ceiling(s.Sum(c => c >= 0x3000 ? size : size * .56) * scale);

    private static IEnumerable<string> Chunks(string s, int count)
    {
        if (s.Length == 0) { yield return "无标题"; yield break; }
        for (int i = 0; i < s.Length; i += count) yield return s.Substring(i, Math.Min(count, s.Length - i));
    }

    private static Chart Line(string key, string title, List<(string Label, long? Value)> values,
        string color, double textScale = 1)
    {
        const int height = 490;
        int maxLabelLength = values.Select(v => v.Value?.ToString("N0").Length ?? 0)
            .DefaultIfEmpty().Max();
        // Keep the plot width independent of textScale. Otherwise the overview
        // shrinks the wider SVG back into the same cell and cancels the font increase.
        // Labels that grow close together are handled by the collision checks below.
        int width = Math.Max(1200, values.Count * Math.Max(100, maxLabelLength * 16) + 160);
        var b = Begin(width, height, title);
        long max = Math.Max(1, values.Where(v => v.Value.HasValue).Select(v => v.Value!.Value).DefaultIfEmpty().Max());
        int n = values.Count;
        if (n == 0) return End(key, title, b, width, height);
        double xStep = n <= 1 ? 0 : (width - 160d) / (n - 1);
        var points = new List<string>();
        var pointLabels = new List<(double X, double Y, string Label)>();
        for (int i = 0; i < n; i++)
        {
            double x = 80 + i * xStep;
            b.Append(Text(x, 465, values[i].Label, 15, "#52647a", "middle", textScale));
            if (values[i].Value is not long v)
            {
                if (points.Count > 1) b.Append($"<polyline points='{string.Join(' ', points)}' fill='none' stroke='{color}' stroke-width='3'/>");
                points.Clear(); continue;
            }
            double y = 340 - 200d * v / max;
            points.Add($"{x.ToString("F1", CultureInfo.InvariantCulture)},{y.ToString("F1", CultureInfo.InvariantCulture)}");
            b.Append($"<circle cx='{x.ToString("F1", CultureInfo.InvariantCulture)}' cy='{y.ToString("F1", CultureInfo.InvariantCulture)}' r='5' fill='{color}'/>");
            pointLabels.Add((x, y, v.ToString("N0")));
        }
        if (points.Count > 1) b.Append($"<polyline points='{string.Join(' ', points)}' fill='none' stroke='{color}' stroke-width='3'/>");
        b.Append($"<line x1='80' y1='350' x2='{width - 80}' y2='350' stroke='#b7c7d9'/>");
        var occupied = new List<(double Left, double Top, double Right, double Bottom)>();
        foreach (var (x, y, label) in pointLabels.OrderByDescending(p => p.Y))
        {
            double halfWidth = EstimateWidth(label, 15, textScale) / 2d + 5;
            foreach (int offset in new[] { -17, 28, -42, 53, -67, 78, -92, 103, -117, 128 })
            {
                double baseline = y + offset * textScale;
                var box = (Left: x - halfWidth, Top: baseline - 16 * textScale,
                    Right: x + halfWidth, Bottom: baseline + 4);
                if (box.Top < 58 || box.Bottom > 425 || occupied.Any(other =>
                    box.Left < other.Right && box.Right > other.Left &&
                    box.Top < other.Bottom && box.Bottom > other.Top)) continue;
                occupied.Add(box);
                b.Append(Text(x, baseline, label, 15, "#243447", "middle", textScale));
                break;
            }
        }
        return End(key, title, b, width, height);
    }

    private static Chart Heatmap(List<Entry> entries, int year, Options options, DateOnly latest,
        double textScale = 1)
    {
        const int width = 1200, height = 550;
        string title = $"{year}年逐日字数热力图";
        var b = Begin(width, height, title);
        var byDay = entries.Where(e => e.Day.Year == year).GroupBy(e => e.Day)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Words));
        int max = Math.Max(1, byDay.Values.DefaultIfEmpty().Max());
        for (int month = 1; month <= 12; month++)
        {
            int y = 90 + (month - 1) * 36;
            b.Append(Text(30, y + 17, $"{month}月", 15, "#52647a", scale: textScale));
            for (int day = 1; day <= DateTime.DaysInMonth(year, month); day++)
            {
                var when = new DateOnly(year, month, day);
                bool inRange = (options.Start is null || when >= options.Start)
                    && (options.End is null || when <= options.End) && when <= latest;
                int words = byDay.GetValueOrDefault(when);
                int shade = inRange ? (int)Math.Round(225 - 185d * Math.Sqrt((double)words / max)) : 233;
                string fill = inRange ? $"rgb({shade},{Math.Min(255, shade + 18)},240)" : "#e9edf2";
                int x = 86 + (day - 1) * 34;
                b.Append($"<rect x='{x}' y='{y}' width='28' height='27' rx='4' fill='{fill}'><title>{when:yyyy-MM-dd}：{(inRange ? words.ToString("N0") + " 字" : "范围外")}</title></rect>");
            }
        }
        for (int day = 1; day <= 31; day += 2) b.Append(Text(98 + (day - 1) * 34, 538, day.ToString(), 12, "#52647a", "middle", textScale));
        return End("heatmap", title, b, width, height);
    }

    internal static Chart Overview(List<Chart> charts)
    {
        const int width = 2480, margin = 20, gap = 24;
        var groups = new[] { new[] { "daily", "monthly" }, new[] { "yearly", "monthlyLine" },
            new[] { "heatmap" }, new[] { "longest", "streak" } };
        var active = groups.Select(keys =>
        {
            var row = charts.Where(c => keys.Contains(c.Key)).ToList();
            if (row.Count == 2 && row.All(c => c.BarRows is not null))
            {
                int targetHeight = row.Max(c => c.Height);
                row = row.Select(c => c.Height == targetHeight ? c :
                    Bars(c.Key, c.Title, c.BarRows!, c.BarColor, c.LongTitles,
                        c.BarUnit, c.TextScale, targetHeight)).ToList();
            }
            return row;
        }).Where(g => g.Count > 0).ToList();
        int RowHeight(List<Chart> group) => group.Count == 1
            ? (int)Math.Ceiling(group[0].Height * (width - 2d * margin) / group[0].Width)
            : group.Max(c => c.Height);
        int height = 115 + active.Sum(RowHeight) + Math.Max(0, active.Count - 1) * gap + margin;
        var b = Begin(width, height, "侠客日记 · 写作统计");
        int y = 95;
        foreach (var group in active)
        {
            int x = margin;
            int rowHeight = RowHeight(group);
            foreach (var chart in group)
            {
                int cellWidth = group.Count == 1 ? width - 2 * margin : (width - 2 * margin - gap) / 2;
                // Inline child SVG instead of external images: browser canvas can export the overview PNG.
                var inner = chart.Svg;
                int beginning = inner.IndexOf('>') + 1;
                int ending = inner.LastIndexOf("</svg>", StringComparison.Ordinal);
                b.Append($"<svg x='{x}' y='{y}' width='{cellWidth}' height='{rowHeight}' viewBox='0 0 {chart.Width} {chart.Height}' preserveAspectRatio='xMinYMin meet'>");
                b.Append(inner[beginning..ending]).Append("</svg>");
                x += cellWidth + gap;
            }
            y += rowHeight + gap;
        }
        return End("overview", "综合概览", b, width, height);
    }

    private static StringBuilder Begin(int width, int height, string title)
    {
        var b = new StringBuilder($"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}' viewBox='0 0 {width} {height}'>");
        b.Append($"<rect width='{width}' height='{height}' rx='16' fill='#f7f9fc'/>");
        b.Append(Text(26, 44, title, 25, "#20354d"));
        return b;
    }
    private static Chart End(string key, string title, StringBuilder b, int width, int height)
    {
        b.Append("</svg>"); return new Chart(key, title, b.ToString(), width, height);
    }
    private static string Text(double x, double y, string value, int size, string color,
        string anchor = "start", double scale = 1)
        => $"<text x='{x.ToString("F1", CultureInfo.InvariantCulture)}' y='{y.ToString("F1", CultureInfo.InvariantCulture)}' fill='{color}' font-size='{Math.Max(1, (int)Math.Round(size * scale))}' font-family='Microsoft YaHei,Noto Sans CJK SC,sans-serif' text-anchor='{anchor}'>{Escape(value)}</text>";
    private static string Escape(string value) =>
        SecurityElement.Escape(new string(value.Where(XmlConvert.IsXmlChar).ToArray())) ?? "";
}
