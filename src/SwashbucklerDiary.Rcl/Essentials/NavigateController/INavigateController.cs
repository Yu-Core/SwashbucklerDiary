namespace SwashbucklerDiary.Rcl.Essentials
{
    public interface INavigateController
    {
        event Action<HistoryAction>? OnHistoryActionAdded;
        event Action<Func<HistoryAction, bool>>? OnHistoryActionRemoved;
        event Action<AboutNavigationAction>? OnAboutNavigationActionAdded;
        event Action<Func<AboutNavigationAction, bool>>? OnAboutNavigationActionRemoved;
        event Action<string>? OnPageCacheRemoved;
        event Action? OnBackPressed;

        bool DisableNavigate { get; set; }

        void RemovePageCache(string url);

        void AddHistoryAction(Func<bool> action);

        void AddHistoryAction(Func<Task<bool>> asyncAction);

        void RemoveHistoryAction(Func<bool> action);

        void RemoveHistoryAction(Func<Task<bool>> asyncAction);

        void AddAboutNavigationAction(Action<NavigationActionContext> action);

        void AddAboutNavigationAction(Func<NavigationActionContext, Task> func);

        void RemoveAboutNavigationAction(Action<NavigationActionContext> action);

        void RemoveAboutNavigationAction(Func<NavigationActionContext, Task> func);

        void BackPressed();
    }
}
