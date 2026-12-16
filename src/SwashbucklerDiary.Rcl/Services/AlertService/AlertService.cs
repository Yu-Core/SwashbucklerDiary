using Masa.Blazor;
using SwashbucklerDiary.Rcl.Essentials;

namespace SwashbucklerDiary.Rcl.Services
{
    public class AlertService : IAlertService
    {
        private readonly IPopupService _popupService = default!;

        private readonly BreakpointService _breakpointService = default!;

        private readonly ISettingService _settingService = default!;

        private readonly INavigateController _navigateController = default!;

        public AlertService(IPopupService popupService,
            BreakpointService breakpointService,
            ISettingService settingService,
            INavigateController navigateController)
        {
            _popupService = popupService;
            _breakpointService = breakpointService;
            _settingService = settingService;
            _navigateController = navigateController;
        }

        public Task EnqueueSnackbarAsync(string? message, int? timeout = null) => EnqueueSnackbarAsync(null, message, AlertTypes.None, timeout);

        public Task EnqueueSnackbarAsync(string? title, string? message, int? timeout = null) => EnqueueSnackbarAsync(title, message, AlertTypes.None, timeout);

        private async Task EnqueueSnackbarAsync(string? title, string? message, AlertTypes type, int? timeout = null)
        {
            int timeout2 = timeout ?? _settingService.Get(s => s.AlertTimeout);
            await _popupService.EnqueueSnackbarAsync(new()
            {
                Title = title,
                Content = message,
                Type = type,
                Timeout = timeout2,
                Closeable = _breakpointService.Breakpoint.SmAndUp
            }).ConfigureAwait(false);
        }

        public Task ErrorAsync(string? message, int? timeout = null) => ErrorAsync(null, message, timeout);

        public Task ErrorAsync(string? title, string? message, int? timeout = null) => EnqueueSnackbarAsync(title, message, AlertTypes.Error, timeout);

        public Task InfoAsync(string? message, int? timeout = null) => InfoAsync(null, message, timeout);

        public Task InfoAsync(string? title, string? message, int? timeout = null) => EnqueueSnackbarAsync(title, message, AlertTypes.Info, timeout);

        public Task SuccessAsync(string? message, int? timeout = null) => SuccessAsync(null, message, timeout);

        public Task SuccessAsync(string? title, string? message, int? timeout = null) => EnqueueSnackbarAsync(title, message, AlertTypes.Success, timeout);

        public Task WarningAsync(string? message, int? timeout = null) => WarningAsync(null, message, timeout);

        public Task WarningAsync(string? title, string? message, int? timeout = null) => EnqueueSnackbarAsync(title, message, AlertTypes.Warning, timeout);

        public void StartLoading(string? content = null, bool opacity = true)
        {
            _navigateController.DisableNavigate = true;
            _popupService.ShowLoader(options =>
            {
                options.Content = content;
                options.Size = 48;
                if (!opacity)
                {
                    options.BackgroundOpacity = 0;
                    options.Color = null;
                }
            });
        }

        public void StopLoading()
        {
            _navigateController.DisableNavigate = false;
            _popupService.HideLoader();
        }
    }
}
