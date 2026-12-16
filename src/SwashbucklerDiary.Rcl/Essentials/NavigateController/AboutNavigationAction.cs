namespace SwashbucklerDiary.Rcl.Essentials
{
    public class AboutNavigationAction
    {
        public PathString? Path { get; set; }
        public Action<NavigationActionContext>? Action { get; set; }
        public Func<NavigationActionContext, Task>? Func { get; set; }
    }

    public class NavigationActionContext
    {
        public string? Path { get; set; }
        public string? CurrentPath { get; set; }
        public string? TargetPath { get; set; }
    }
}
