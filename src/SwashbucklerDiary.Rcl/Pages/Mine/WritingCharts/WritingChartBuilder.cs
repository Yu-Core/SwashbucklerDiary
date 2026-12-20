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
    private const int ChartTitleFontSize = 25;
    private const int BarLabelFontSize = 18;
    private const int BarValueFontSize = 15;
    private const int LineLabelFontSize = 15;
    internal sealed record Entry(Guid Id, DateOnly Day, string Title, int Words, string Content);
    internal sealed record Chart(string Key, string Title, string Svg, int Width, int Height)
    {
        internal string DataUrl => "data:image/svg+xml;base64," +
            Convert.ToBase64String(Encoding.UTF8.GetBytes(Svg));
        internal List<(string Label, long Value)>? BarRows { get; init; }
        internal string BarColor { get; init; } = "";
        internal bool LongTitles { get; init; }
        internal string BarUnit { get; init; } = "字";
        internal double TitleScale { get; init; } = 1;
        internal double LabelScale { get; init; } = 1;
        internal int[]? RowHeights { get; init; }
    }
    internal sealed record FontScale(double Title = 1, double Label = 1);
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
            d.Title ?? "无标题", d.GetWordCount(), d.Content ?? "")).ToList();

    internal static List<Chart> Build(List<Entry> source, Options options,
        IReadOnlyDictionary<string, FontScale>? fonts = null)
    {
        FontScale Font(string key)
        {
            var setting = fonts is not null && fonts.TryGetValue(key, out var found)
                ? found : new FontScale();
            return setting;
        }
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
                    .Take(options.DailyTop).Select(x => (x.Item1, x.Item2)).ToList(), "#4b86c5", font: Font("daily")));
        if (options.Monthly)
            charts.Add(Bars("monthly", $"单月总字数 Top {options.MonthlyTop}",
                filtered.GroupBy(d => (d.Day.Year, d.Day.Month))
                    .Select(g => (g.Key, Words: (long)g.Sum(d => d.Words)))
                    .OrderByDescending(x => x.Words).ThenBy(x => x.Key)
                    .Take(options.MonthlyTop)
                    .Select(x => ($"{x.Key.Year}年{x.Key.Month:00}月", x.Words)).ToList(), "#51a49a", font: Font("monthly")));
        // Deliberately include excluded diaries in the two trend lines only.
        List<(string Label, long? Value)>? yearlyValues = null;
        List<(string Label, long? Value)>? monthlyValues = null;
        if (options.YearlyLine)
        {
            var totals = full.GroupBy(d => d.Day.Year)
                .ToDictionary(g => g.Key, g => (long)g.Sum(d => d.Words));
            yearlyValues = Enumerable.Range(totals.Keys.Min(),
                totals.Keys.Max() - totals.Keys.Min() + 1)
                .Select(y => (y.ToString(), (long?)totals.GetValueOrDefault(y))).ToList();
        }
        if (options.MonthlyLine)
        {
            var totals = full.Where(d => d.Day.Year == monthlyYear)
                .GroupBy(d => d.Day.Month)
                .ToDictionary(g => g.Key, g => (long)g.Sum(d => d.Words));
            monthlyValues = Enumerable.Range(1, 12).Select(month =>
                {
                    var first = new DateOnly(monthlyYear, month, 1);
                    var last = new DateOnly(monthlyYear, month, DateTime.DaysInMonth(monthlyYear, month));
                    // Months wholly outside selected range are absent, not zero.
                    long? words = (options.Start is not null && last < options.Start)
                        || (options.End is not null && first > options.End)
                        || first > latest ? null : totals.GetValueOrDefault(month);
                    return ($"{month}月", words);
                }).ToList();
        }
        // Both trend charts use the same SVG width so the same font scale
        // renders at the same visual size in the overview and single images.
        int lineMargin = Math.Max(NaturalLineMargin(yearlyValues), NaturalLineMargin(monthlyValues));
        int lineWidth = Math.Max(NaturalLineWidth(yearlyValues, lineMargin), NaturalLineWidth(monthlyValues, lineMargin));
        if (yearlyValues is not null)
            charts.Add(Line("yearly", "年度总字数", yearlyValues, "#4475bd", Font("yearly"), lineWidth, lineMargin));
        if (monthlyValues is not null)
            charts.Add(Line("monthlyLine", $"{monthlyYear}年月度总字数", monthlyValues, "#c9854d", Font("monthlyLine"), lineWidth, lineMargin));
        if (options.Heatmap) charts.Add(Heatmap(filtered, heatmapYear, options, latest, Font("heatmap")));
        if (options.Longest)
            charts.Add(Bars("longest", $"单篇最长日记 Top {options.LongestTop}",
                filtered.OrderByDescending(d => d.Words).ThenBy(d => d.Day).ThenBy(d => d.Id)
                    .Take(options.LongestTop).Select(d =>
                        ($"{d.Day:yyyy-MM-dd}  {d.Title}", (long)d.Words)).ToList(), "#a384be", true, font: Font("longest")));
        if (options.Streak)
            charts.Add(Bars("streak", $"连续写作天数 Top {options.StreakTop}",
                Streaks(filtered).Take(options.StreakTop)
                    .Select(s => ($"{s.Start:yyyy-MM-dd} 至 {s.End:yyyy-MM-dd}", (long)s.Days))
                    .ToList(), "#d28a7a", false, "天", Font("streak")));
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
        string color, bool longTitles = false, string unit = "字", FontScale? font = null,
        int? targetHeight = null, int[]? sharedRowHeights = null)
    {
        font ??= new FontScale();
        double textScale = font.Label;
        const int width = 1200;
        int titleLineLength = Math.Clamp((int)(650 / (BarLabelFontSize * textScale)), 6, 32);
        // A shared bar origin keeps bars comparable. Right-align every label
        // immediately beside that origin, regardless of its own length.
        int labelWidth = rows.Select(row => longTitles
            ? Math.Max(EstimateWidth(row.Label.Length >= 12 ? row.Label[..12] : row.Label, BarLabelFontSize, textScale),
                Chunks(row.Label.Length >= 12 ? row.Label[12..] : row.Label, titleLineLength)
                    .Max(chunk => EstimateWidth(chunk, BarLabelFontSize, textScale)))
            : EstimateWidth(row.Label, BarLabelFontSize, textScale)).DefaultIfEmpty(120).Max();
        // Date ranges may need two lines at large text sizes; give the labels a
        // bounded column and move the bar origin no farther than necessary.
        int streakColumn = Math.Clamp((int)Math.Ceiling(350 * textScale), 350, 800);

        if (key == "streak")
        {
            labelWidth = rows.Select(row =>
            {
                string[] parts = row.Label.Split(" 至 ", 2, StringSplitOptions.None);
                int fullWidth = (int)Math.Ceiling(
                    EstimateWidth(row.Label, BarLabelFontSize, textScale) * 1.15);

                if (parts.Length == 2 && fullWidth > streakColumn)
                {
                    return (int)Math.Ceiling(1.15 * Math.Max(
                        EstimateWidth(parts[0], BarLabelFontSize, textScale),
                        EstimateWidth($"至 {parts[1]}", BarLabelFontSize, textScale)));
                }

                return fullWidth;
            }).DefaultIfEmpty(100).Max();
        }

        int barX = Math.Clamp(labelWidth + 30, 180, longTitles ? 800 : 600);
        if (key == "streak")
            barX = Math.Clamp(labelWidth + 45, 100, 850);
        // Allocate enough vertical space for every character of a long title.
        int[] rowHeights = rows.Select(r => longTitles
            ? (int)Math.Ceiling((42 + 20 * Chunks(
                r.Label.Length >= 12 ? r.Label[12..] : r.Label,
                titleLineLength).Count()) * textScale)
            : (int)Math.Ceiling((key == "streak" &&
                EstimateWidth(r.Label, BarLabelFontSize, textScale) * 1.15 > barX - 45
                ? 44 : 38) * textScale)).ToArray();
        int rowStart = Math.Max(110, (int)Math.Ceiling(30 * font.Title + 75));
        if (sharedRowHeights is not null &&
            sharedRowHeights.Length == rowHeights.Length)
        {
            rowHeights = sharedRowHeights;
        }
        int naturalHeight = Math.Max(260, rowStart + 30 + rowHeights.Sum());
        int height = Math.Max(naturalHeight, targetHeight ?? naturalHeight);
        // Only a paired chart in the overview supplies targetHeight. Its extra
        // height goes into the actual bars, not an empty area below the plot.
        int extra = sharedRowHeights is null && targetHeight is not null && rows.Count > 0
            ? Math.Max(0, height - (rowStart + 30 + rowHeights.Sum())) : 0;
        int extraPerRow = rows.Count > 0 ? extra / rows.Count : 0;
        int remainder = rows.Count > 0 ? extra % rows.Count : 0;
        var b = Begin(width, height, title, font.Title);
        if (rows.Count == 0) b.Append(Text(600, 160, "当前范围内无数据", 20, "#697586", "middle", textScale));
        long max = Math.Max(1, rows.Select(x => x.Value).DefaultIfEmpty().Max());
        // Keep the longest-diary bars close together when the paired streak chart
        // is taller; center the compact group inside the available chart area.
        int y = rowStart;
        for (int i = 0; i < rows.Count; i++)
        {
            var label = rows[i].Label;

            int addedHeight = extraPerRow + (i < remainder ? 1 : 0);
            int thickness = 14 + addedHeight;

            // 当前行的垂直中心
            double centerY = y + (rowHeights[i] + addedHeight) / 2d;

            if (longTitles)
            {
                string datePart = label.Length >= 12 ? label[..12] : "";
                string rest = label.Length >= 12 ? label[12..] : label;

                var chunks = Chunks(rest, titleLineLength).ToList();

                double firstBaseline = centerY
                    - (22 + (chunks.Count - 1) * 20) * textScale / 2
                    + 2 * textScale;

                b.Append(Text(
                    barX - 18, firstBaseline,
                    datePart, BarLabelFontSize, "#40516a", "end", textScale));

                for (int j = 0; j < chunks.Count; j++)
                {
                    b.Append(Text(
                        barX - 18,
                        firstBaseline + (22 + j * 20) * textScale,
                        chunks[j], BarLabelFontSize, "#40516a", "end", textScale));
                }

                b.Append($"<title>{Escape(label)}</title>");
            }
            else
            {
                string[] streakParts = label.Split(
                    " 至 ", 2, StringSplitOptions.None);

                if (key == "streak" &&
                    streakParts.Length == 2 &&
                    EstimateWidth(label, BarLabelFontSize, textScale) * 1.15 > barX - 45)
                {
                    string secondLine = $"至 {streakParts[1]}";

                    double streakLabelLeft = barX - 18 - Math.Max(
                        EstimateWidth(streakParts[0], BarLabelFontSize, textScale),
                        EstimateWidth(secondLine, BarLabelFontSize, textScale));

                    b.Append(Text(
                        streakLabelLeft, centerY - 4 * textScale,
                        streakParts[0], BarLabelFontSize, "#40516a", "start", textScale));

                    b.Append(Text(
                        streakLabelLeft, centerY + 16 * textScale,
                        secondLine, BarLabelFontSize, "#40516a", "start", textScale));
                }
                else
                {
                    b.Append(Text(
                        barX - 18, centerY + 6 * textScale,
                        label, BarLabelFontSize, "#40516a", "end", textScale));
                }
            }

            double rightEdge = key == "streak" ? width - 40d : 1080d;

            int length = (int)Math.Round(
                (rightEdge - barX) * rows[i].Value / max);

            // Center the combined value label and bar against the row label.
            // Approximate the value text ascent by its font size.
            double barY = centerY + 10 * textScale - thickness / 2d;

            b.Append(
                $"<rect x='{barX}' " +
                $"y='{barY.ToString("F1", CultureInfo.InvariantCulture)}' " +
                $"width='{Math.Max(2, length)}' height='{thickness}' " +
                $"rx='7' fill='{color}'/>");

            b.Append(Text(
                barX, barY - 5 * textScale,
                $"{rows[i].Value:N0} {unit}",
                BarValueFontSize, "#40516a", "start", textScale));

            y += rowHeights[i] + addedHeight;
        }
        return End(key, title, b, width, height) with
        {
            BarRows = rows,
            BarColor = color,
            LongTitles = longTitles,
            BarUnit = unit,
            TitleScale = font.Title,
            LabelScale = font.Label,
            RowHeights = rowHeights
        };
    }

    private static int EstimateWidth(string s, int size, double scale = 1) =>
        (int)Math.Ceiling(s.Sum(c => c >= 0x3000 ? size : size * .56) * scale);

    private static IEnumerable<string> Chunks(string s, int count)
    {
        if (s.Length == 0) { yield return "无标题"; yield break; }
        for (int i = 0; i < s.Length; i += count) yield return s.Substring(i, Math.Min(count, s.Length - i));
    }

    private static int NaturalLineMargin(List<(string Label, long? Value)>? values)
    {
        // Reserve room for the first and last labels, even at 300%.
        // The margin does not change with font settings, so increasing the
        // font cannot make the entire chart shrink inside the overview.
        if (values is null) return 80;
        int widest = values.Select(v => Math.Max(
            EstimateWidth(v.Label, LineLabelFontSize, 3),
            EstimateWidth(v.Value?.ToString("N0") ?? "", LineLabelFontSize, 3)))
            .DefaultIfEmpty().Max();
        return Math.Max(80, (int)Math.Ceiling(widest / 2d + 18));
    }

    private static int NaturalLineWidth(List<(string Label, long? Value)>? values, int margin)
    {
        if (values is null) return 1200;
        int maxLabelLength = values.Select(v => v.Value?.ToString("N0").Length ?? 0)
            .DefaultIfEmpty().Max();
        return Math.Max(1200, values.Count * Math.Max(100, maxLabelLength * 16) + 2 * margin);
    }

    private static Chart Line(string key, string title, List<(string Label, long? Value)> values,
        string color, FontScale font, int width, int margin)
    {
        double textScale = font.Label;
        // Allocate only the space needed above the data and below the x labels.
        double titleBottom = TitleBaseline(font.Title) + 6;
        int plotTop = (int)Math.Ceiling(titleBottom + 28 * textScale + 4);
        const int plotHeight = 176;
        int plotBottom = plotTop + plotHeight + 10;
        int axisLabelY = plotBottom + (int)Math.Ceiling(LineLabelFontSize * textScale + 20);
        int height = axisLabelY + (int)Math.Ceiling(6 * textScale + 12);
        var b = Begin(width, height, title, font.Title);
        long max = Math.Max(1, values.Where(v => v.Value.HasValue).Select(v => v.Value!.Value).DefaultIfEmpty().Max());
        int n = values.Count;
        if (n == 0) return End(key, title, b, width, height);
        double xStep = n <= 1 ? 0 : (width - 2d * margin) / (n - 1);
        var points = new List<string>();
        var pointLabels = new List<(double X, double Y, string Label)>();
        for (int i = 0; i < n; i++)
        {
            double x = n == 1 ? width / 2d : margin + i * xStep;
            b.Append(Text(x, axisLabelY, values[i].Label, LineLabelFontSize, "#52647a", "middle", textScale));
            if (values[i].Value is not long v)
            {
                if (points.Count > 1) b.Append($"<polyline points='{string.Join(' ', points)}' fill='none' stroke='{color}' stroke-width='3'/>");
                points.Clear(); continue;
            }
            double y = plotBottom - 10 - (plotBottom - 10d - plotTop) * v / max;
            points.Add($"{x.ToString("F1", CultureInfo.InvariantCulture)},{y.ToString("F1", CultureInfo.InvariantCulture)}");
            b.Append($"<circle cx='{x.ToString("F1", CultureInfo.InvariantCulture)}' cy='{y.ToString("F1", CultureInfo.InvariantCulture)}' r='5' fill='{color}'/>");
            pointLabels.Add((x, y, v.ToString("N0")));
        }
        if (points.Count > 1) b.Append($"<polyline points='{string.Join(' ', points)}' fill='none' stroke='{color}' stroke-width='3'/>");
        b.Append($"<line x1='{margin}' y1='{plotBottom}' x2='{width - margin}' y2='{plotBottom}' stroke='#b7c7d9'/>");
        var occupied = new List<(double Left, double Top, double Right, double Bottom)>();
        foreach (var (x, y, label) in pointLabels.OrderByDescending(p => p.Y))
        {
            double halfWidth = EstimateWidth(label, LineLabelFontSize, textScale) / 2d + 5;
            foreach (int offset in new[] { -11, 23, -31, 43, -51, 63, -71, 83, -91, 103 })
            {
                double baseline = y + offset * textScale;
                var box = (Left: x - halfWidth, Top: baseline - (LineLabelFontSize + 1) * textScale,
                    Right: x + halfWidth, Bottom: baseline + 4);
                if (box.Top < titleBottom || box.Bottom > plotBottom - 2 || occupied.Any(other =>
                    box.Left < other.Right && box.Right > other.Left &&
                    box.Top < other.Bottom && box.Bottom > other.Top)) continue;
                occupied.Add(box);
                b.Append(Text(x, baseline, label, LineLabelFontSize, "#243447", "middle", textScale));
                break;
            }
        }
        return End(key, title, b, width, height);
    }

    private static Chart Heatmap(List<Entry> entries, int year, Options options, DateOnly latest,
        FontScale font)
    {
        double textScale = font.Label;
        const int width = 1200;
        int pitch = Math.Max(36, (int)Math.Ceiling(23 * textScale));
        int firstRow = Math.Max(90, (int)Math.Ceiling(30 * font.Title + 70));
        int height = firstRow + 12 * pitch + (int)Math.Ceiling(35 * textScale);
        string title = $"{year}年逐日字数热力图";
        var b = Begin(width, height, title, font.Title);
        var byDay = entries.Where(e => e.Day.Year == year).GroupBy(e => e.Day)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Words));
        int max = Math.Max(1, byDay.Values.DefaultIfEmpty().Max());
        for (int month = 1; month <= 12; month++)
        {
            int y = firstRow + (month - 1) * pitch;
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
        for (int day = 1; day <= 31; day += 2) b.Append(Text(98 + (day - 1) * 34,
            firstRow + 12 * pitch + 16 * textScale, day.ToString(), 12, "#52647a", "middle", textScale));
        return End("heatmap", title, b, width, height);
    }

    internal static Chart Overview(List<Chart> charts, double titleScale = 1)
    {
        const int width = 2480, margin = 20, gap = 24;
        var groups = new[] { new[] { "daily", "monthly" }, new[] { "yearly", "monthlyLine" },
            new[] { "heatmap" }, new[] { "longest", "streak" } };
        var active = groups.Select(keys =>
        {
            var row = charts.Where(c => keys.Contains(c.Key)).ToList();
            if (row.Count == 2 && row.All(c => c.BarRows is not null))
            {
                bool sameCount = row[0].BarRows!.Count == row[1].BarRows!.Count;

                if (sameCount)
                {
                    // 每一对对应行取较大的所需高度
                    int[] sharedHeights = row[0].RowHeights!
                        .Zip(row[1].RowHeights!, (a, b) => Math.Max(a, b))
                        .ToArray();

                    row = row.Select(c =>
                        Bars(c.Key, c.Title, c.BarRows!, c.BarColor, c.LongTitles,
                            c.BarUnit, new FontScale(c.TitleScale, c.LabelScale),
                            sharedRowHeights: sharedHeights)
                    ).ToList();
                }
                else
                {
                    int targetHeight = row.Max(c => c.Height);

                    row = row.Select(c => c.Height == targetHeight ? c :
                        Bars(c.Key, c.Title, c.BarRows!, c.BarColor, c.LongTitles,
                            c.BarUnit, new FontScale(c.TitleScale, c.LabelScale),
                            targetHeight)
                    ).ToList();
                }
            }
            return row;
        }).Where(g => g.Count > 0).ToList();
        int CellWidth(List<Chart> group) => group.Count == 1
            ? width - 2 * margin : (width - 2 * margin - gap) / 2;
        int RowHeight(List<Chart> group) => group.Max(c =>
            (int)Math.Ceiling(c.Height * (double)CellWidth(group) / c.Width));
        int startY = Math.Max(95, (int)Math.Ceiling(30 * titleScale + 65));
        int height = startY + active.Sum(RowHeight) + Math.Max(0, active.Count - 1) * gap + margin;
        var b = Begin(width, height, "侠客日记 · 写作统计", titleScale);
        int y = startY;
        foreach (var group in active)
        {
            int x = margin;
            int rowHeight = RowHeight(group);
            foreach (var chart in group)
            {
                int cellWidth = CellWidth(group);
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

    private static double TitleBaseline(double titleScale) => Math.Max(44, 27 * titleScale + 12);

    private static StringBuilder Begin(int width, int height, string title, double titleScale = 1)
    {
        var b = new StringBuilder($"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}' viewBox='0 0 {width} {height}'>");
        b.Append($"<rect width='{width}' height='{height}' rx='16' fill='#f7f9fc'/>");
        b.Append(Text(26, TitleBaseline(titleScale), title, ChartTitleFontSize, "#20354d", scale: titleScale));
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
