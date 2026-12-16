namespace SwashbucklerDiary.Rcl.Models
{
    public class TabListItem
    {
        public TabListItem(string title, string value)
        {
            Title = title;
            Value = value;
        }

        public TabListItem(string icon, string title, string value)
        {
            Icon = icon;
            Title = title;
            Value = value;
        }

        public string? Icon { get; set; }

        public string? Title { get; set; }

        public string? Value { get; set; }
    }
}
