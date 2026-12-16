namespace SwashbucklerDiary.Rcl.Essentials
{
    public class NavigateController : INavigateController
    {
        public const string StackBottomRelativePath = "default";

        protected IAppLifecycle _appLifecycle;

        public event Action<HistoryAction>? OnHistoryActionAdded;
        public event Action<Func<HistoryAction, bool>>? OnHistoryActionRemoved;
        public event Action<AboutNavigationAction>? OnAboutNavigationActionAdded;
        public event Action<Func<AboutNavigationAction, bool>>? OnAboutNavigationActionRemoved;
        public event Action<string>? OnPageCacheRemoved;
        public event Action? OnBackPressed;

        public NavigateController(IAppLifecycle appLifecycle)
        {
            _appLifecycle = appLifecycle;
        }

        public bool DisableNavigate { get; set; }

        public void AddHistoryAction(Func<bool> action)
            => AddHistoryAction(action, null);

        public void AddHistoryAction(Func<Task<bool>> asyncAction)
            => AddHistoryAction(null, asyncAction);

        public void RemoveHistoryAction(Func<bool> action)
            => RemoveHistoryAction(it => it.Action == action);

        public void RemoveHistoryAction(Func<Task<bool>> asyncAction)
            => RemoveHistoryAction(it => it.AsyncAction == asyncAction);

        public void AddAboutNavigationAction(Action<NavigationActionContext> action)
            => AddAboutNavigationAction(action, null);

        public void AddAboutNavigationAction(Func<NavigationActionContext, Task> func)
            => AddAboutNavigationAction(null, func);

        public void RemoveAboutNavigationAction(Action<NavigationActionContext> action)
            => RemoveAboutNavigationAction(it => it.Action == action);

        public void RemoveAboutNavigationAction(Func<NavigationActionContext, Task> func)
            => RemoveAboutNavigationAction(it => it.Func == func);

        public void RemovePageCache(string url)
        {
            OnPageCacheRemoved?.Invoke(url);
        }

        public void BackPressed()
        {
            if (OnBackPressed is null)
            {
                _appLifecycle.QuitApp();
            }
            else
            {
                OnBackPressed?.Invoke();
            }
        }

        private void AddHistoryAction(Func<bool>? action = null, Func<Task<bool>>? asyncAction = null)
        {
            var historyAction = new HistoryAction()
            {
                Action = action,
                AsyncAction = asyncAction
            };
            OnHistoryActionAdded?.Invoke(historyAction);
        }

        private void RemoveHistoryAction(Func<HistoryAction, bool> func)
        {
            OnHistoryActionRemoved?.Invoke(func);
        }

        private void AddAboutNavigationAction(Action<NavigationActionContext>? action = null, Func<NavigationActionContext, Task>? func = null)
        {
            var aboutNavigationAction = new AboutNavigationAction()
            {
                Action = action,
                Func = func
            };
            OnAboutNavigationActionAdded?.Invoke(aboutNavigationAction);
        }

        private void RemoveAboutNavigationAction(Func<AboutNavigationAction, bool> func)
        {
            OnAboutNavigationActionRemoved?.Invoke(func);
        }
    }
}
