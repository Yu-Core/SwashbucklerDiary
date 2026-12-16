namespace SwashbucklerDiary.Rcl.Services
{
    public interface IAlertService
    {
        Task EnqueueSnackbarAsync(string? message, int? timeout = null);

        Task EnqueueSnackbarAsync(string? title, string? message, int? timeout = null);

        Task SuccessAsync(string? message, int? timeout = null);

        Task SuccessAsync(string? title, string? message, int? timeout = null);

        Task ErrorAsync(string? message, int? timeout = null);

        Task ErrorAsync(string? title, string? message, int? timeout = null);

        Task InfoAsync(string? message, int? timeout = null);

        Task InfoAsync(string? title, string? message, int? timeout = null);

        Task WarningAsync(string? message, int? timeout = null);

        Task WarningAsync(string? title, string? message, int? timeout = null);

        void StartLoading(string? content = null, bool opacity = true);

        void StopLoading();
    }
}
