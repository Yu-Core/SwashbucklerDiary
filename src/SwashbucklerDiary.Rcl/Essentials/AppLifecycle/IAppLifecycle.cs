namespace SwashbucklerDiary.Rcl.Essentials
{
    public interface IAppLifecycle
    {
        event Action? AfterFirstEntered;
        event Action<ActivationArguments>? Activated;
        event Action? Resumed;
        event Action? Stopped;

        bool IsLaunched { get; }

        ActivationArguments? ActivationArguments { get; set; }

        void NotifyActivated(ActivationArguments arguments);

        void NotifyAfterFirstEntered();

        void NotifyResumed();

        void NotifyStopped();

        /// <summary>
        /// 退出应用
        /// </summary>
        void QuitApp(bool directly = false);
    }
}
