using Microsoft.AspNetCore.Components;
using SqlSugar;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;
using System.Text;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class LogPage : ImportantComponentBase
    {
        private bool showSearch;

        private bool showMenu;

        private bool showFilter;

        private bool showDelete;

        private bool showShare;

        private List<EntryListItem> menuItems = [];

        private List<EntryListItem> shareItems = [];

        private List<LogModel> logs = [];

        private string? search;

        private DateOnly minDate;

        private DateOnly maxDate;

        private Dictionary<string, string> statisticalData = new();

        [Inject]
        private ILogService LogService { get; set; } = default!;

        [Inject]
        private IAppFileSystem AppFileManager { get; set; } = default!;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                await UpdateLogsAsync();
                await HandleAchievements(Achievement.Log);
                StateHasChanged();
            }
        }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            menuItems =
            [
                new(this, "mdi:mdi-delete-outline", "Clear out", OpenDeleteDialog),
                new(this, "share", "Share", OpenShareDialog),
            ];
            shareItems =
            [
                new(this, "description", "Text sharing", ShareText),
                new(this, "draft", "File sharing", ShareLogFile),
            ];
        }

        protected override Task NavigateToBack()
        {
            if (showSearch)
            {
                showSearch = false;
                return Task.CompletedTask;
            }

            return base.NavigateToBack();
        }

        private DateOnly DateOnlyMin => minDate;

        private DateOnly DateOnlyMax => maxDate;

        private bool IsSearchFiltered => !string.IsNullOrWhiteSpace(search);

        private bool IsDateFiltered => DateOnlyMin != default || DateOnlyMax != default;

        private async Task OpenShareDialog()
        {
            if (logs.Count == 0)
            {
                await AlertService.InfoAsync(I18n.T("No logs"));
                return;
            }

            showShare = true;
            StateHasChanged();
        }

        private async Task<string> Share()
        {
            showShare = false;
            if (logs.Count == 0)
            {
                await AlertService.InfoAsync(I18n.T("No logs"));
                return string.Empty;
            }

            StringBuilder text = new();
            foreach (var item in logs)
            {
                text.AppendLine(BuildLogText(item));
                text.AppendLine();
            }

            return text.ToString().TrimEnd();
        }

        private async Task CopyLogAsync(LogModel item)
        {
            await PlatformIntegration.SetClipboardAsync(BuildLogText(item));
            await AlertService.SuccessAsync(I18n.T("Copy successfully"));
        }

        private static string BuildLogText(LogModel item)
        {
            StringBuilder text = new();
            text.AppendLine($"Id: {item.Id}");
            text.AppendLine($"Timestamp: {item.Timestamp:yyyy-MM-dd HH:mm:ss.fff}");
            text.AppendLine($"Level: {item.Level}");
            text.AppendLine($"LevelName: {item.LevelName ?? string.Empty}");
            text.AppendLine($"Message: {item.Message ?? string.Empty}");
            text.AppendLine($"MessageTemplate: {item.MessageTemplate ?? string.Empty}");
            text.AppendLine($"Exception: {item.Exception ?? string.Empty}");
            text.AppendLine($"Properties: {item.Properties ?? string.Empty}");
            text.AppendLine($"SourceContext: {item.SourceContext ?? string.Empty}");
            text.AppendLine($"MachineName: {item.MachineName ?? string.Empty}");
            text.AppendLine($"ThreadId: {item.ThreadId}");
            return text.ToString().TrimEnd();
        }

        private async Task ShareText()
        {
            var text = await Share();
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            await PlatformIntegration.ShareTextAsync(I18n.T("Share")!, text);
        }

        private async Task ShareLogFile()
        {
            var text = await Share();
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            var fn = "Logs.txt";
            string path = await AppFileManager.CreateTempFileAsync(fn, text);
            await PlatformIntegration.ShareFileAsync(I18n.T("Share")!, path);
        }

        private void OpenDeleteDialog()
        {
            showDelete = true;
            StateHasChanged();
        }

        private async Task HandleDelete()
        {
            showDelete = false;
            StateHasChanged();
            bool flag = await LogService.DeleteAsync();
            if (flag)
            {
                logs = [];
                UpdateStatisticalData();
                await AlertService.SuccessAsync(I18n.T("Delete successfully"));
            }
            else
            {
                await AlertService.ErrorAsync(I18n.T("Delete failed"));
            }
        }

        private async Task UpdateLogsAsync()
        {
            Expression<Func<LogModel, bool>> exp = CerateExpression();
            var logs = await LogService.QueryAsync(exp);
            this.logs = logs.OrderByDescending(it => it.Timestamp).ToList();
            UpdateStatisticalData();
        }

        private void UpdateStatisticalData()
        {
            int errorCount = logs.Count(it => string.Equals(it.LevelName, "Error", StringComparison.OrdinalIgnoreCase));
            int warningCount = logs.Count(it => string.Equals(it.LevelName, "Warning", StringComparison.OrdinalIgnoreCase));
            string latestTime = logs.Count == 0 ? "-" : logs.Max(it => it.Timestamp).ToString("HH:mm");

            statisticalData = new Dictionary<string, string>
            {
                ["Log count"] = logs.Count.ToString(),
                ["Error count"] = errorCount.ToString(),
                ["Warning count"] = warningCount.ToString(),
                ["Latest time"] = latestTime,
            };
        }

        private static string GetLevelName(string? levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
            {
                return "Unknown";
            }
            return levelName.ToLowerInvariant() switch
            {
                "information" => "info",
                _ => levelName,
            };
        }

        private static string GetLevelColor(string? levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
            {
                return "primary";
            }

            return levelName.ToLowerInvariant() switch
            {
                "critical" or "fatal" or "error" => "error",
                "warning" => "warning",
                "information" or "info" => "info",
                "debug" or "trace" => "secondary",
                _ => "primary",
            };
        }

        private Expression<Func<LogModel, bool>> CerateExpression()
        {
            var expable = Expressionable.Create<LogModel>();

            if (DateOnlyMin != default)
            {
                DateTime dateTimeMin = DateOnlyMin.ToDateTime(default);
                Expression<Func<LogModel, bool>> expMinDate = it => it.Timestamp >= dateTimeMin;
                expable.And(expMinDate);
            }

            if (DateOnlyMax != default)
            {
                DateTime dateTimeMax = DateOnlyMax.ToDateTime(TimeOnly.MaxValue);
                dateTimeMax = dateTimeMax.AddDays(1);
                Expression<Func<LogModel, bool>> expMaxDate = it => it.Timestamp <= dateTimeMax;
                expable.And(expMaxDate);
            }


            if (IsSearchFiltered)
            {
                Expression<Func<LogModel, bool>> expSearch
                    = it => (it.Message ?? string.Empty).Contains(search ?? string.Empty, StringComparison.CurrentCultureIgnoreCase);
                expable.And(expSearch);
            }

            return expable.ToExpression();
        }
    }
}
