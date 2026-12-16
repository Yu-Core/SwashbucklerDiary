namespace SwashbucklerDiary.Rcl.Essentials
{
    public class HistoryAction
    {
        public PathString? Path { get; set; }

        public Func<bool>? Action { get; set; }

        public Func<Task<bool>>? AsyncAction { get; set; }
    }
}
